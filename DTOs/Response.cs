using System;

namespace MusicApp.DTOs
{
    // The Response<T> class is a generic response DTO (Data Transfer Object) that will be used to standardize API 
    // responses in your ASP.NET Core Web API.
    // This is a generic class, meaning it can work with any data type.
    public class Response<T>  // T is a type parameter (placeholder for an actual type). Example: If we return a list of artists, it becomes: Respons<List<Artist>>.
    {
        // T? means it can be nullable (null when there is an error or no data).
        public T? Data { get; set; }
        public bool Success { get; set; } = true;  // Indicates whether the request was successful or not. Default value: true
        public string Message { get; set; } = string.Empty;
    }
}