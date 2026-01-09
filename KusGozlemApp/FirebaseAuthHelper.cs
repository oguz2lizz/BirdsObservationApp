using System;
using System.Threading.Tasks;
using Firebase.Auth;
using Firebase.Auth.Providers;

namespace KusGozlemApp
{
    public class FirebaseAuthHelper
    {
        private static string ApiKey = "AIzaSyBbVWrhSHvxEFFOLwAJrC2tPka_TbqaY1o"; // geçerli bir API anahtarı kullan

        private static FirebaseAuthClient GetClient()
        {
            var config = new FirebaseAuthConfig
            {
                ApiKey = ApiKey,
                AuthDomain = "kusgozlemapp.firebaseapp.com",
                Providers = new FirebaseAuthProvider[]
                {
                    new EmailProvider()
                }
            };

            return new FirebaseAuthClient(config);
        }

        public static async Task<string> RegisterUserAsync(string email, string password)
        {
            try
            {
                var client = GetClient();
                var result = await client.CreateUserWithEmailAndPasswordAsync(email, password);
                return "Kayıt başarılı: " + result.User.Info.Email;
            }
            catch (FirebaseAuthException ex)
            {
                if (ex.Reason == AuthErrorReason.EmailExists)
                {
                    return "Bu e-posta adresi zaten kayıtlı.";
                }
                else
                {
                    return "Firebase Hatası: " + ex.Reason.ToString();
                }
            }
            catch (Exception ex)
            {
                return "Beklenmeyen bir hata oluştu: " + ex.Message;
            }
        }
        public static async Task<string> SendPasswordResetAsync(string email)
        {
            try
            {
                var client = GetClient();
                await client.ResetEmailPasswordAsync(email);
                return "Şifre sıfırlama e-postası gönderildi.";
            }
            catch (Firebase.Auth.FirebaseAuthException ex)
            {
                return "Hata: " + ex.Reason.ToString();
            }
            catch (Exception ex)
            {
                return "Beklenmeyen hata: " + ex.Message;
            }
        }

        public static async Task<string> LoginUserAsync(string email, string password)
        {
            try
            {
                var client = GetClient();
                var result = await client.SignInWithEmailAndPasswordAsync(email, password);
                return "Giriş başarılı: " + result.User.Info.Email;
            }
            catch (FirebaseAuthException ex)
            {
                return "Giriş başarısız: " + ex.Reason.ToString();
            }
            catch (Exception ex)
            {
                return "Beklenmeyen hata: " + ex.Message;
            }
        }

    }
}
