using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http.Json;
using System.Text.Json;
using UserManagementUsingRazor.Models;

namespace UserManagementUsingRazor.Pages.User
{
    public class CreateModel : PageModel
    {
        [BindProperty]
        public UserModel NewUser { get; set; }

        private readonly IHttpClientFactory _clientFactory;

        public CreateModel(IHttpClientFactory clientFactory) => _clientFactory = clientFactory;

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid) return Page();

            var client = _clientFactory.CreateClient("MyAPI");
            var response = await client.PostAsJsonAsync("Users/createUser", NewUser);
            var jsonUserData = JsonSerializer.Serialize(NewUser, new JsonSerializerOptions { WriteIndented = true });
            Console.WriteLine("Isi UserData yang dikirim:");
            Console.WriteLine(jsonUserData);
            Console.WriteLine($"Response Status Code: {response.StatusCode}");

            if (response.IsSuccessStatusCode)
            {
                TempData["SuccessMessage"] = "User baru berhasil ditambahkan!";
                return RedirectToPage("/Index");
            }
            ModelState.AddModelError("", "Gagal menyimpan data.");
            return Page();
        }
    }
}
