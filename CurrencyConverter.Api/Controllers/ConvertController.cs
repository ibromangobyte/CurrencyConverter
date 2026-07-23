using System;
using CurrencyConverter.Core.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CurrencyConverter.Api.Controllers
{
    /// <summary>
    /// API Controller exposing endpoints for currency string conversions.
    /// </summary>
    /// <remarks>
    /// Follows the Single Responsibility Principle (SRP) by managing HTTP transport concerns,
    /// delegation to domain services, and HTTP response mapping.
    /// </remarks>
    [ApiController]
    [Route("api/convert")]
    public class ConvertController : ControllerBase
    {
        private readonly ICurrencyConversionService _conversionService;

        /// <summary>
        /// Initializes a new instance of the <see cref="ConvertController"/> class.
        /// </summary>
        /// <param name="conversionService">The orchestration service injected via Dependency Injection.</param>
        public ConvertController(ICurrencyConversionService conversionService)
        {
            _conversionService = conversionService;
        }

        /// <summary>
        /// Converts a numerical currency string into its English words representation.
        /// </summary>
        /// <param name="input">The raw numeric currency input passed via query string (e.g., "123.45").</param>
        /// <returns>An HTTP 200 response with the text result, or HTTP 400/500 on failure.</returns>
        /// <response code="200">Returns the successfully converted words representation.</response>
        /// <response code="400">If the input fails format or range validation rules.</response>
        /// <response code="500">If an unhandled server error occurs.</response>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult ConvertCurrency([FromQuery] string input)
        {
            try
            {
                string result = _conversionService.ConvertToCurrencyWords(input);
                return Ok(new { success = true, input = input, result = result });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { success = false, error = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { success = false, error = ex.Message });
            }
        }
    }
}