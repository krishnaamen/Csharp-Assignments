using System;

namespace Assignment3
{
    public class UrlParser
    {
        public string Path { get; set; }
        public string Id { get; set; }
        public bool HasId { get; set; }

        public bool ParseUrl(string url)
        {
            var urlArray = url.Split('/', StringSplitOptions.RemoveEmptyEntries);
//should fail
            if (urlArray.Length < 2 || urlArray[0] != "api" || urlArray[1] != "categories")
            {
                HasId = false;
                return false;
            }
            if (urlArray.Length == 2 && urlArray[0] == "api" && urlArray[1] == "categories")
            {
                HasId = false;
                Path = "/api/categories";
                return true;
            }
            if (urlArray.Length == 3 && urlArray[0] == "api" && urlArray[1] == "categories" && int.TryParse(urlArray[2], out int id))
            {

                HasId = true;
                Id = urlArray[2];
                Path = $"/{urlArray[0]}/{urlArray[1]}";
                return true;
            }
            


            return false;
        }


        
       


    }
}