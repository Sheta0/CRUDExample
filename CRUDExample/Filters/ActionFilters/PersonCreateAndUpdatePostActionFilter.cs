using CRUDExample.Controllers;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.Rendering;
using ServiceContracts.Contracts;
using ServiceContracts.DTOs;

namespace CRUDExample.Filters.ActionFilters
{
    public class PersonCreateAndUpdatePostActionFilter(ICountriesService countriesService, ILogger<PersonCreateAndUpdatePostActionFilter> logger) : IAsyncActionFilter
    {
        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            // Logic before the action executes
            if (context.Controller is PersonsController personsController)
            {
                if (!personsController.ModelState.IsValid)
                {
                    List<CountryResponse>? countries = await countriesService.GetAllCountries();
                    personsController.ViewBag.Countries = countries.Select(country =>
                        new SelectListItem
                        {
                            Text = country.CountryName,
                            Value = country.CountryID.ToString()
                        }
                    );

                    personsController.ViewBag.Errors = personsController.ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();

                    var personRequest = context.ActionArguments["personRequest"] as PersonAddRequest;
                    context.Result = personsController.View(personRequest); // shortcircuit the action execution (skips the next action filters and action) and return the view with the model
                }
                else
                {
                    // Proceed to the next action filter or action method
                    await next();
                }
            }
            else
            {
                await next();
            }
            logger.LogInformation("After PersonCreateAndUpdatePostActionFilter executed.");
        }
    }
}
