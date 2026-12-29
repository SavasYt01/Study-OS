using StudyOS.App.Data;
using StudyOS.App.Services;
using Xunit;

namespace StudyOS.Tests;

public sealed class QuestionDetailsTests
{
    [Fact]
    public async Task Seed_AddsOnlyApprovedDetails_AndPreservesCustomMetadata()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var repository = new EntityRepository(temp.Context);
        var seed = new EducationContentSeedService(repository);
        await seed.SeedAsync();

        var service = new EducationContentService(repository);
        var detail = await service.GetTopicAsync("tyt-mat-01");
        Assert.NotNull(detail);
        Assert.Equal(4, detail.Questions.Count);
        Assert.Equal("easy", detail.Questions[0].Difficulty);
        Assert.Equal("Kolay", detail.Questions[0].DifficultyLabel);
        Assert.Contains("12/20", detail.Questions[0].OptionAExplanation, StringComparison.Ordinal);
        Assert.Equal("normal", detail.Questions[2].Difficulty);

        var other = await service.GetTopicAsync("tyt-mat-02");
        Assert.NotNull(other);
        Assert.All(other.Questions, question => Assert.Null(question.Difficulty));
        Assert.Equal(4, await CountAsync(repository, "SELECT COUNT(*) AS n FROM question_details;"));

        var questionId = detail.Questions[0].Id;
        await repository.ExecuteAsync(
            """
            UPDATE question_details
            SET difficulty = 'hard', option_a_explanation = 'Kullanıcı tarafından değiştirildi'
            WHERE question_id = $id;
            """,
            ("$id", questionId));

        Assert.Equal(0, await seed.SeedAsync());
        var custom = Assert.Single(await repository.QueryAsync(
            "SELECT difficulty, option_a_explanation FROM question_details WHERE question_id = $id;",
            ("$id", questionId)));
        Assert.Equal("hard", custom.Text("difficulty"));
        Assert.Equal("Kullanıcı tarafından değiştirildi", custom.Text("option_a_explanation"));
    }

    [Fact]
    public async Task AnswerQuiz_ReturnsSelectedOptionExplanation_AndKeepsGeneralExplanation()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var repository = new EntityRepository(temp.Context);
        await new EducationContentSeedService(repository).SeedAsync();
        var service = new EducationContentService(repository);
        var question = (await service.GetTopicAsync("tyt-mat-01"))!.Questions[0];
        var wrong = question.CorrectOption == "A" ? "B" : "A";

        var result = await service.AnswerQuizAsync(question.Id, wrong);

        Assert.False(result.IsCorrect);
        Assert.Equal(question.GetOptionExplanation(wrong), result.ChosenOptionExplanation);
        Assert.Equal(question.Explanation, result.Explanation);
        Assert.Contains(question.GetOptionExplanation(wrong)!, result.ChosenOptionExplanation, StringComparison.Ordinal);
    }

    [Fact]
    public void QuestionModule_UsesDetailsTableWithoutChangingQuestionIdentity()
    {
        var definition = ModuleCatalog.All["questions"];

        Assert.Equal("question_details", definition.ExtraTable);
        Assert.Equal("question_id", definition.ExtraKeyColumn);
        Assert.Contains(definition.Fields, field => field.Key == "difficulty");
        Assert.Contains(definition.Fields, field => field.Key == "option_a_explanation");
        Assert.Contains(definition.Fields, field => field.Key == "option_d_explanation");
        Assert.DoesNotContain(definition.ExtraFieldKeys!, key => key == "correct_option");
    }

    private static async Task<int> CountAsync(EntityRepository repository, string sql)
    {
        var rows = await repository.QueryAsync(sql);
        return Convert.ToInt32(rows[0].Number("n"));
    }
}
