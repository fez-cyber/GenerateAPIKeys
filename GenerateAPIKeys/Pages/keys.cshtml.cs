using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections.Generic;
using GenerateAPIKeys.Models;

namespace GenerateAPIKeys.Pages
{
    [Authorize(Policy = "AdminOnly")]
    public class KeysModel : PageModel
    {
        private readonly ApiKeyRepository _repo;
        private readonly ApiKeyService _service;

        public KeysModel(ApiKeyRepository repo, ApiKeyService service)
        {
            _repo = repo;
            _service = service;
        }

        public List<ApiKeyEntity> Keys { get; private set; } = [];

        public CreatedApiKey? NewlyCreatedKey { get; private set; }

        public void OnGet()
        {
            Keys = _repo.List().ToList();
        }

        public void OnPostCreate()
        {
            NewlyCreatedKey = _service.Create(
                scopes: new[] { "summarize", "analyze" },
                ttlDays: 90,
                description: "Admin-generated");

            Keys = _repo.List().ToList();
        }

        public void OnPostRevoke(string keyId)
        {
            _repo.Revoke(keyId);
            Keys = _repo.List().ToList();
        }
    }
}






