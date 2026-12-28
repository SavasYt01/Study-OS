using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using StudyOS.App.Data;
using StudyOS.App.Models;
using StudyOS.App.Services;
using StudyOS.App.Services.Integration.Sorbil;
using StudyOS.App.Services.Learning;
using StudyOS.App.ViewModels;
using Xunit;

namespace StudyOS.Tests;

/// <summary>
/// Faz 29 — Arayüz metin bütünlüğü: ComboBox seçim kutularında ham record
/// ToString'i yerine okunur etiket, Sorbil Merkezi'nin sorbil.org Eğitimler
/// düzeni (özet KPI + kategori çipleri + etiketli formlar) ve taşma önlemleri.
/// </summary>
public sealed class Phase29UiTextTests
{
    // ---- ComboBox seçim kutusu ToString override'ları ----

    [Fact]
    public void MixedQuizTrackOption_ToString_ReturnsReadableLabel()
    {
        Assert.Equal("Tüm rotalar (976 soru)", new MixedQuizTrackOption("", "Tüm rotalar", 976).ToString());
        Assert.Equal("TYT Matematik (120 soru)", new MixedQuizTrackOption("tyt-mat", "TYT Matematik", 120).ToString());
    }

    [Fact]
    public void TeachingTopicOption_ToString_ReturnsTitle()
    {
        Assert.Equal("Üslü ifadeler", new TeachingTopicOption("konu-1", "Üslü ifadeler", "tyt").ToString());
    }

    [Fact]
    public void WrongQuestionLookupOption_ToString_ReturnsDisplay()
    {
        Assert.Equal("Matematik", new WrongQuestionLookupOption(1, "Matematik").ToString());
        Assert.Equal("Belirsiz", new WrongQuestionLookupOption(null, "Belirsiz").ToString());
    }

    [Fact]
    public void LookupItem_ToString_ReturnsLabel()
    {
        Assert.Equal("85+", new LookupItem("85", "85+").ToString());
    }

    [Fact]
    public void ListeningExercise_ToString_ReturnsSourceTitle()
    {
        var exercise = new ListeningExercise("k", "She went home.", "Ünite 2", "ipucu");
        Assert.Equal("Ünite 2", exercise.ToString());
    }

    [Fact]
    public void LibraryPdfCandidate_ToString_ReturnsTitle()
    {
        Assert.Equal("A2 Kitap.pdf", new LibraryPdfCandidate(3, "A2 Kitap.pdf").ToString());
    }

    [Fact]
    public void CurriculumTopicItem_ToString_ReturnsDisplay()
    {
        Assert.Equal("TYT → Sayılar", new CurriculumTopicItem("a", "tyt", "TYT → Sayılar").ToString());
    }

    [Fact]
    public void ContentTrackItem_ToString_ReturnsTitle()
    {
        var track = new ContentTrackItem("k", "TYT Matematik", "", "", "", "", 12, 3);
        Assert.Equal("TYT Matematik", track.ToString());
    }

    [Fact]
    public void TopicListItem_ToString_ReturnsTitle()
    {
        var topic = new TopicListItem("t", "tyt", "Üslü İfadeler", "Özet", "not_started", "draft", 25);
        Assert.Equal("Üslü İfadeler", topic.ToString());
    }

    // ---- Sorbil Merkezi: sorbil.org Eğitimler düzeni ----

    [Fact]
    public void SorbilCenterView_UsesReadableLabelsWithoutChangingStoredKeys()
    {
        Assert.Equal("Ders başladı", ExternalLearningDefaults.GetActivityTypeLabel("lesson_started"));
        Assert.Equal("Destekleyici eşleştirme", ExternalLearningDefaults.GetMappingTypeLabel("supplementary"));
        Assert.Equal("Sorbil öncelikli", ExternalLearningService.GetRouteModeLabel(ExternalLearningService.SorbilPrimary));

        var mapping = new ExternalCourseMappingItem(1, 2, "track", "topic", "skill", "supplementary", true);
        Assert.Equal("supplementary", mapping.MappingType);
        Assert.Equal("Destekleyici eşleştirme", mapping.MappingTypeLabel);

        var xaml = File.ReadAllText(TestPaths.AppFile("Views", "SorbilCenterView.xaml"));
        Assert.Contains("Binding ActivityTypeOptions", xaml);
        Assert.Contains("Binding MappingTypeOptions", xaml);
        Assert.Contains("Binding ActivityTypeLabel", xaml);
        Assert.Contains("Binding MappingTypeLabel", xaml);
        Assert.Contains("SelectedValuePath=\"Value\"", xaml);
    }

    [Fact]
    public void SorbilCenterView_RouteGuidanceUsesUserLanguage()
    {
        var xaml = File.ReadAllText(TestPaths.AppFile("Views", "SorbilCenterView.xaml"));
        var viewModel = File.ReadAllText(TestPaths.AppFile("ViewModels", "SorbilCenterViewModel.cs"));
        var service = File.ReadAllText(TestPaths.AppFile("Services", "Learning", "ExternalLearningService.cs"));

        Assert.Contains("varsayılan: StudyOS öncelikli", xaml);
        Assert.Contains("CommandParameter=\"{Binding}\" Style=\"{StaticResource BlackPrimaryButtonStyle}\"", xaml);
        Assert.DoesNotContain("guard entegrasyonu eksik", viewModel);
        Assert.DoesNotContain("EnglishHubViewModel", service);
        Assert.DoesNotContain("kelime tekrarı/SRS", service);
    }

    [Fact]
    public void SorbilCenterView_UsesSummaryKpisAndCategoryChips()
    {
        var xaml = File.ReadAllText(TestPaths.AppFile("Views", "SorbilCenterView.xaml"));

        // Özet istatistikler: büyük sayı + küçük etiket (eski düz etiket binding'i kalktı).
        Assert.Contains("Binding ExternalMinutesValue", xaml);
        Assert.Contains("Binding InternalMinutesValue", xaml);
        Assert.Contains("Binding CombinedMinutesValue", xaml);
        Assert.Contains("Binding ActiveCoursesValue", xaml);
        Assert.DoesNotContain("ExternalMinutesLabel", xaml);
        Assert.DoesNotContain("CombinedLabel", xaml);

        // Kategori çipleri: seçim + vurgu.
        Assert.Contains("ItemsSource=\"{Binding CategoryChips}\"", xaml);
        Assert.Contains("SetCategoryFilterCommand", xaml);
        Assert.Contains("Binding IsSelected", xaml);
        Assert.Contains("TextOnAccentBrush", xaml);
    }

    [Fact]
    public void SorbilCenterView_FormFieldsAreLabeled()
    {
        var xaml = File.ReadAllText(TestPaths.AppFile("Views", "SorbilCenterView.xaml"));

        // Her form alanında görünür etiket (placeholder'sız TextBox sorunu).
        var labelCount = CountOccurrences(xaml, "FieldLabelStyle");
        Assert.True(labelCount >= 12, $"Beklenen en az 12 alan etiketi, bulundu: {labelCount}");

        Assert.Contains("AutomationProperties.Name=\"Paket\"", xaml);
        Assert.Contains("AutomationProperties.Name=\"Kurs adı\"", xaml);
        Assert.Contains("AutomationProperties.Name=\"Süre (dk)\"", xaml);
        Assert.Contains("AutomationProperties.Name=\"Üyelik durumu\"", xaml);

        // Ham servis değeri ("unknown") arayüzde baştan yazılmaz.
        Assert.DoesNotContain(">unknown<", xaml);
    }

    [Fact]
    public void SorbilCenterView_LongTextsWrapInsteadOfOverflow()
    {
        var xaml = File.ReadAllText(TestPaths.AppFile("Views", "SorbilCenterView.xaml"));

        var wrapCount = CountOccurrences(xaml, "TextWrapping=\"Wrap\"");
        Assert.True(wrapCount >= 15, $"Beklenen en az 15 TextWrapping, bulundu: {wrapCount}");

        // Uzun URL kırpılır, komşu öğelere taşmaz.
        Assert.Contains("TextTrimming=\"CharacterEllipsis\"", xaml);
    }

    [Fact]
    public void MixedQuizView_KapsamComboBoxShowsReadableLabel()
    {
        var xaml = File.ReadAllText(TestPaths.AppFile("Views", "MixedQuizView.xaml"));

        Assert.Contains("DisplayMemberPath=\"Label\"", xaml);
        Assert.Contains("AutomationId=\"MixedQuizTrackSelect\"", xaml);
    }

    [Fact]
    public void EmptyMessages_DoNotLeavePhantomSpace()
    {
        // Boş mesaj/bağlam TextBlock'ları satır yüksekliği bırakmaz (iç içe boşluk).
        var sorbil = File.ReadAllText(TestPaths.AppFile("Views", "SorbilCenterView.xaml"));
        Assert.Contains("Binding ErrorMessage, Converter={StaticResource StringToVisibility}", sorbil);
        Assert.Contains("Binding StatusMessage, Converter={StaticResource StringToVisibility}", sorbil);

        var billy = File.ReadAllText(TestPaths.AppFile("Views", "BillyView.xaml"));
        Assert.Contains("Binding ContextSummary, Converter={StaticResource StringToVisibility}", billy);
        // Rehberli öğretim ComboBox'ları UIA'da adlandırılmıştır.
        Assert.Contains("AutomationProperties.Name=\"Rehberli öğretim konusu\"", billy);
        Assert.Contains("AutomationProperties.Name=\"Ders zorluğu\"", billy);
    }

    [Fact]
    public void SorbilCenterView_HeadingsDoNotDuplicate()
    {
        var xaml = File.ReadAllText(TestPaths.AppFile("Views", "SorbilCenterView.xaml"));
        // PageHeader başlığı ile iç başlık aynı metni tekrar etmez.
        Assert.Contains("üyelik ve kurs yönetimi", xaml);
    }

    // ---- VM: kategori filtresi gerçek kursları süzer ----

    [Fact]
    public async Task CategoryFilter_FiltersRealCourses()
    {
        var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        using (temp)
        {
            var repository = new EntityRepository(temp.Context);
            var external = new ExternalLearningService(repository);
            var sorbil = new SorbilIntegrationService(external);
            var viewModel = new SorbilCenterViewModel(sorbil, new StudyPlanService(repository), external);
            await viewModel.LoadAsync();

            // Çipler gerçek kategorilerden oluşur; yalnız biri seçili başlar.
            Assert.Contains(viewModel.CategoryChips, c => c.Key == SorbilCenterViewModel.AllCategoriesFilter);
            Assert.Equal(SorbilIntegrationService.Categories.Count + 1, viewModel.CategoryChips.Count);
            Assert.Single(viewModel.CategoryChips, c => c.IsSelected);

            await sorbil.AddCourseAsync("Kurs A", "Yazılım", null, null);
            await sorbil.AddCourseAsync("Kurs B", "Yabancı Dil", null, null);
            await viewModel.LoadAsync();
            Assert.Equal(2, viewModel.FilteredCourses.Count());

            // Kategori seçimi gerçek kursları süzer.
            viewModel.SetCategoryFilterCommand.Execute("Yazılım");
            Assert.Equal("Yazılım", viewModel.SelectedCategoryFilter);
            Assert.Equal("Kurs A", Assert.Single(viewModel.FilteredCourses).Title);
            Assert.Single(viewModel.CategoryChips, c => c.IsSelected && c.Key == "Yazılım");

            // "Tümü" filreyi kaldırır.
            viewModel.SetCategoryFilterCommand.Execute(SorbilCenterViewModel.AllCategoriesFilter);
            Assert.Equal(2, viewModel.FilteredCourses.Count());
            Assert.Single(viewModel.CategoryChips, c => c.IsSelected);
        }
    }

    [Fact]
    public async Task MembershipStatus_UnknownIsHiddenFromUi()
    {
        var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        using (temp)
        {
            var repository = new EntityRepository(temp.Context);
            var external = new ExternalLearningService(repository);
            var sorbil = new SorbilIntegrationService(external);
            var viewModel = new SorbilCenterViewModel(sorbil, new StudyPlanService(repository), external);
            await viewModel.LoadAsync();

            // Servis varsayılanı "unknown" arayüzde boş görünür.
            Assert.Equal("", viewModel.MembershipStatus);

            // Kullanıcı boş durumu kaydettiğinde yine "unknown" olarak saklanır (şema korunur).
            viewModel.MembershipStatus = "";
            await viewModel.SaveMembershipCommand.ExecuteAsync(null);
            var membership = await sorbil.GetMembershipAsync();
            Assert.Equal("unknown", membership.Status);
        }
    }

    [Fact]
    public void BillyCancelAction_UsesCorrectTurkishWording()
    {
        var xaml = File.ReadAllText(TestPaths.AppFile("Views", "BillyView.xaml"));

        Assert.Contains("Content=\"Yanıt isteğini iptal et\"", xaml);
        Assert.DoesNotContain("Yanıt istemini iptal et", xaml);
    }

    private static int CountOccurrences(string text, string needle)
    {
        var count = 0;
        var index = 0;
        while ((index = text.IndexOf(needle, index, StringComparison.Ordinal)) >= 0)
        {
            count++;
            index += needle.Length;
        }

        return count;
    }
}
