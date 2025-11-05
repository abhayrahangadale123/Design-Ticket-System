using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;

namespace DesignTicketing_system.CustomHelper
{
    public class FileUploadHelper
    {
        public static List<UploaderResponseModel> UploadFile(HttpFileCollectionBase Files, string DirectoryName)
        {
            List<UploaderResponseModel> UploadedFiles = new List<UploaderResponseModel>();
            try
            {
                foreach (string key in Files)
                {
                    HttpPostedFileBase file = Files[key];
                    if (file != null && file.ContentLength > 0)
                    {
                        var fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName); // Retain the file extension
                        var companyDirectory = Path.Combine("~/Uploads", UserManager.User.CompanyID.ToString(), DirectoryName);

                        var shortenedDirectoryName = GetShortenedDirectoryName(companyDirectory);

                        var filePath = Path.Combine(shortenedDirectoryName, fileName);

                        var directoryPath = HttpContext.Current.Server.MapPath(shortenedDirectoryName);
                        if (!Directory.Exists(directoryPath))
                        {
                            Directory.CreateDirectory(directoryPath);
                        }

                        var fullPath = HttpContext.Current.Server.MapPath(filePath);

                        file.SaveAs(fullPath);

                        UploaderResponseModel newUpload = new UploaderResponseModel();
                        newUpload.FilePath = filePath.Replace("~", ""); // Adjust the file path as needed
                        UploadedFiles.Add(newUpload);
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionLogging.LogException(ex);
            }
            return UploadedFiles;
        }

        private static string GetShortenedDirectoryName(string directoryPath)
        {
            const int maxDirectoryLength = 200;
            return directoryPath.Substring(0, Math.Min(directoryPath.Length, maxDirectoryLength));
        }
        public class UploaderResponseModel
        {

            public string FilePath { get; set; }
            public int GoogleDrive_ID { get; set; }

        }
    }
}