using Google.Cloud.Firestore;

namespace UserRoles.Services
{
    public class FirestoreService : IFirestoreService
    {
        private readonly FirestoreDb _firestoreDb;

        public FirestoreService(IConfiguration configuration)
        {
            var projectId = configuration["Firebase:ProjectId"];
            var credentialPath = configuration["Firebase:CredentialPath"];

            Environment.SetEnvironmentVariable("GOOGLE_APPLICATION_CREDENTIALS", credentialPath);

            _firestoreDb = FirestoreDb.Create(projectId);
        }

        public async Task<bool> UserExistsAsync(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            email = email.Trim().ToLower();

            string[] collections =
            {
                "clientUsers",
                "adminUsers",
                "users",
                "userDetails"
            };

            string[] emailFields =
            {
                "email",
                "Email",
                "userEmail",
                "emailAddress"
            };

            foreach (var collectionName in collections)
            {
                var docs = await _firestoreDb.Collection(collectionName).GetSnapshotAsync();

                foreach (var doc in docs.Documents)
                {
                    var data = doc.ToDictionary();

                    foreach (var fieldName in emailFields)
                    {
                        if (data.ContainsKey(fieldName))
                        {
                            var firestoreEmail = data[fieldName]?.ToString()?.Trim().ToLower();

                            if (firestoreEmail == email)
                                return true;
                        }
                    }
                }
            }

            return false;
        }
    }
}