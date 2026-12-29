using StudyOS.App.Models;

namespace StudyOS.App.Services;

/// <summary>
/// Onaylanan tyt-mat-01 sorularının şık bazlı açıklamaları ve zorlukları.
/// Başka konulara veya mevcut kullanıcı metinlerine metadata uydurulmaz.
/// </summary>
public static class EducationQuestionFeedbackCatalog
{
    public static readonly IReadOnlyList<QuestionDetailSeed> Details =
    [
        new(
            "tyt-mat-01",
            "3/5 + 1/4 işleminin sonucu kaçtır?",
            "easy",
            "Pay ve paydayı ayrı ayrı toplamak kesirleri toplamaz. Önce paydalar eşitlenmeli: 3/5 = 12/20, 1/4 = 5/20.",
            "Doğru. 12/20 + 5/20 = 17/20.",
            "7/20, 3/5'in 2/20 alınmasıyla oluşur. 3/5 = 12/20'dir; doğru toplam 17/20'dir.",
            "4/20, payları 3 + 1 = 4 alıp paydayı 20 seçme hatasıdır. 3/5 = 12/20 olduğundan pay 12 olmalı."),
        new(
            "tyt-mat-01",
            "Aşağıdakilerden hangisi irrasyoneldir?",
            "easy",
            "√16 = 4'tür; 4 rasyonel bir tam sayıdır.",
            "0,25 = 25/100 = 1/4'tür; rasyonel kesirdir.",
            "Doğru. 7 tam kare değildir; √7 rasyonel kesir olarak yazılamaz, irrasyoneldir.",
            "-3/2 bir rasyonel kesirdir; irrasyonel değildir."),
        new(
            "tyt-mat-01",
            "20 − 6 ÷ 3 × 2 işleminin sonucu kaçtır?",
            "normal",
            "Doğru. Çarpma/bölme önce: 6 ÷ 3 = 2, 2 × 2 = 4; 20 − 4 = 16.",
            "12 doğru değildir. 6 ÷ 3 × 2 = 4 olduğundan 20 − 4 = 16 olmalı; 20 − 8 = 12 hesaplaması yanlış ara sonuca dayanır.",
            "9 doğru değildir. 6 ÷ 3 × 2 = 4 olduğundan sonuç 20 − 4 = 16'dır; 20 − 11 = 9 hesaplaması yanlış ara sonuca dayanır.",
            "8 doğru değildir. 6 ÷ 3 × 2 = 4 olduğundan sonuç 16'dır; 20 − 12 = 8 hesaplaması yanlış ara sonuca dayanır."),
        new(
            "tyt-mat-01",
            "126 sayısının 3'e bölümünde kalan kaçtır?",
            "easy",
            "Doğru. 126 = 3 × 42; kalan 0'dır.",
            "1, 126'nın 3'e tam bölünmediğini gösterir. Oysa 126 = 3 × 42 olduğundan kalan 0'dır.",
            "2, 126'nın 3'e tam bölünmediğini gösterir. 126 = 3 × 42 olduğundan kalan 0'dır.",
            "3, bölenden büyük veya eşit bir kalan olamaz; kalan 0 ile 2 arasındadır. 126 = 3 × 42 olduğundan kalan 0'dır.")
    ];
}
