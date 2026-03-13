using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http.Json;
using System.Text.Json;
using UserManagementUsingRazor.Models;


namespace UserManagementUsingRazor.Pages.User
{
    public class EditModel : PageModel
    {
        [BindProperty]
        public UserUpdateRequestDTO? UserData { get; set; }

        private readonly IHttpClientFactory _clientFactory;

        public EditModel(IHttpClientFactory clientFactory) => _clientFactory = clientFactory;

        public async Task OnGetAsync(int id)
        {
            var client = _clientFactory.CreateClient("MyAPI");
            UserData = await client.GetFromJsonAsync<UserUpdateRequestDTO>($"Users/getUserById/{id}");
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {

            if (!ModelState.IsValid)
            {
                //console error model state
                var errors = ModelState.Values.SelectMany(v => v.Errors);
                foreach (var error in errors)
                {
                    Console.WriteLine($"Model Error: {error.ErrorMessage}");
                }
                return Page();
            }
            try
            {
                if (UserData == null)
                {
                    ModelState.AddModelError("", "User data is missing.");
                    return Page();
                }

                var payload = new
                {
                    // send UserID as string
                    UserID = UserData.UserID.ToString() ?? "0",
                    Username = UserData.Username ?? string.Empty,
                    Firstname = UserData.Firstname ?? string.Empty,
                    Lastname = UserData.Lastname ?? string.Empty,
                    IsActive = UserData.IsActive
                };


                var client = _clientFactory.CreateClient("MyAPI");
                var response = await client.PutAsJsonAsync("Users/updateUser", payload);
                var jsonUserData = JsonSerializer.Serialize(UserData, new JsonSerializerOptions { WriteIndented = true });
                if (response.IsSuccessStatusCode)
                {
                    TempData["SuccessMessage"] = "User berhasil diubah!";
                    return RedirectToPage("/Index");

                }
                ModelState.AddModelError("", "Gagal mengupdate data ke API.");

            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Koneksi Gagal: {ex.Message}");
            }

            return Page();
        }
    }
}
