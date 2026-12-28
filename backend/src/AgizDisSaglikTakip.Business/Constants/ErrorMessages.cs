namespace AgizDisSaglikTakip.Business.Constants;

// Birden fazla Manager sınıfında tekrar eden hata metinleri — SonarQube'ün
// "aynı string 4+ kez geçiyor, sabit yap" uyarısı (S1192) üzerine eklendi.
public static class ErrorMessages
{
    public const string UserNotFound = "Kullanıcı bulunamadı.";
    public const string GoalNotFound = "Hedef bulunamadı.";
    public const string DemoAccountLocked = "Demo hesabı silinemez ve e-postası değiştirilemez.";
}
