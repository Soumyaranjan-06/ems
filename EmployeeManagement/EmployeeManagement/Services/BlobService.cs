using Azure.Storage.Blobs;

namespace EmployeeManagement.Services
{
    public class BlobService : IBlobService
    {
        private readonly string _connectionString;

        public BlobService(IConfiguration config)
        {
            _connectionString = config["AzureStorage:ConnectionString"];
        }


        public async Task<string> UploadProfileImageAsync(IFormFile file)
        {
            return await UploadFileAsync(file, "profile-images");
        }


        public async Task<List<string>> UploadDocumentsAsync(List<IFormFile> files)
        {
            var urls = new List<string>();

            foreach (var file in files)
            {
                var url = await UploadFileAsync(file, "documents");
                urls.Add(url);
            }

            return urls;
        }

        public async Task<string> UploadFileAsync(IFormFile file, string containerName)
        {
            var blobServiceClient = new BlobServiceClient(_connectionString);

            var containerClient = blobServiceClient.GetBlobContainerClient(containerName);

            await containerClient.CreateIfNotExistsAsync();

            var blobName = Guid.NewGuid() + Path.GetExtension(file.FileName);

            var blobClient = containerClient.GetBlobClient(blobName);

            using var stream = file.OpenReadStream();
            await blobClient.UploadAsync(stream, overwrite: true);

            return blobClient.Uri.ToString();
        }

        public async Task DeleteFileAsync(string fileUrl)
        {
            if (string.IsNullOrEmpty(fileUrl))
                return;

            var blobServiceClient = new BlobServiceClient(_connectionString);

            var uri = new Uri(fileUrl);

            var segments = uri.AbsolutePath.Split('/', StringSplitOptions.RemoveEmptyEntries);

            if (segments.Length < 2)
                return;

            string containerName = segments[0];
            string blobName = string.Join("/", segments.Skip(1));

            var containerClient = blobServiceClient.GetBlobContainerClient(containerName);

            var blobClient = containerClient.GetBlobClient(blobName);

            await blobClient.DeleteIfExistsAsync();
        }
    }
}