using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.CodeAnalysis.Scripting;
using System.Net.Http.Json;
using System.Text.Json;
using UserManagementUsingRazor.Models;

namespace UserManagementUsingRazor.Pages.User
{
    public class ApiErrorResponse
    {
        public string message { get; set; }
    }
    public class LoginModel : PageModel
    {
        [BindProperty]
        public UserLoginRequestDTO UserLogin { get; set; }

        private readonly IHttpClientFactory _clientFactory;

        public LoginModel(IHttpClientFactory clientFactory) => _clientFactory = clientFactory;

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid) return Page();

            var client = _clientFactory.CreateClient("MyAPI");
            var response = await client.PostAsJsonAsync("Users/login", UserLogin);
            var jsonUserData = JsonSerializer.Serialize(UserLogin, new JsonSerializerOptions { WriteIndented = true });
            if (response.IsSuccessStatusCode)
            {
                TempData["SuccessMessage"] = "Berhasil Login!";
                return RedirectToPage("/Index");
            }
            try
            {
                // Baca JSON error dari API
                //var errorData = await response.Content.ReadFromJsonAsync<ApiErrorResponse>();
                var errorData = await response.Content.ReadFromJsonAsync<ApiErrorResponse>();
                Console.WriteLine(errorData);

                if (errorData != null && !string.IsNullOrEmpty(errorData.message))
                {
                    Console.WriteLine("masuk sini");
                    // Masukkan pesan dari API ke ModelState agar tampil di UI
                    TempData["ErrorMessage"] = "Gagal Login!" + errorData.message;
                    ModelState.AddModelError("", errorData.message);
                }
                else
                {
                    ModelState.AddModelError("", "Terjadi kesalahan yang tidak diketahui.");
                }
            }
            catch
            {
                // Jika API tidak mengembalikan JSON atau format berbeda
                ModelState.AddModelError("", $"Gagal Login. Status: {response.StatusCode}");
            }
            return Page();
        }
    }
}


