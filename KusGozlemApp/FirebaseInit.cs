using FirebaseAdmin;
using Google.Apis.Auth.OAuth2;

namespace KusGozlemApp
{
    public static class FirebaseInit
    {
        public static void InitFirebase()
        {
            if (FirebaseApp.DefaultInstance == null)
            {
                FirebaseApp.Create(new AppOptions()
                {
                    Credential = GoogleCredential.FromFile("firebase-key.json.json") // .json dosyanın adı
                });
            }
        }
    }
}
