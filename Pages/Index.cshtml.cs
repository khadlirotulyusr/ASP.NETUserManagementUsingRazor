using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using UserManagementUsingRazor.Models;

namespace UserManagementUsingRazor.Pages
{
    public class IndexModel : PageModel
    {
        private readonly IHttpClientFactory _clientFactory;
        public IndexModel(IHttpClientFactory clientFactory) => _clientFactory = clientFactory;

        public List<UserModel> Users { get; set; } = new List<UserModel>();
        public async Task OnGetAsync()
        {
            var client = _clientFactory.CreateClient("MyAPI");
            try
            {
                Users = await client.GetFromJsonAsync<List<UserModel>>("Users/getAllUser") ?? new();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Koneksi Gagal: {ex.Message}");
            }
        }

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            var client = _clientFactory.CreateClient("MyAPI");

            // Memanggil API Delete
            var response = await client.DeleteAsync($"Users/deleteUser/{id}");

            if (response.IsSuccessStatusCode)
            {
                TempData["SuccessMessage"] = "User berhasil dihapus!";
            }
            else
            {
                TempData["ErrorMessage"] = "Gagal menghapus user dari server.";
            }

            return RedirectToPage();
        }
    }
}
