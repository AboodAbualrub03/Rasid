using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Rasid.Data;
using Rasid.DTOs;
using Rasid.Entities;
using Rasid.Services;

namespace Rasid.Controllers
{
    [ApiController]
    [Route("api/wallet")]
    [Authorize]
    public class WalletController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly WalletService _walletService;

        public WalletController(AppDbContext db, WalletService walletService)
        {
            _db = db;
            _walletService = walletService;
        }

        [HttpGet]
        public async Task<IActionResult> GetMyWallet()
        {
            Guid userId = GetUserId();

            Wallet? wallet = await _db.Wallets.FirstOrDefaultAsync(w => w.UserId == userId);
            if (wallet == null)
            {
                return NotFound();
            }

            WalletResponse response = new WalletResponse();
            response.WalletId = wallet.Id;
            response.Balance = wallet.Balance;
            return Ok(response);
        }

        [HttpPost("deposit")]
        public async Task<IActionResult> Deposit(DepositRequest request)
        {
            try
            {
                WalletResponse? result = await _walletService.DepositAsync(GetUserId(), request.Amount);
                if (result == null)
                {
                    return NotFound();
                }

                return Ok(result);
            }
            catch (DbUpdateConcurrencyException)
            {
                return Conflict(new { message = "Wallet was updated by another request. Try again." });
            }
        }

        private Guid GetUserId()
        {
            return Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        }
    }
}