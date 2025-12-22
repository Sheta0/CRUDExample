using CRUDExample.Controllers;
using Microsoft.AspNetCore.Mvc.Filters;
using ServiceContracts.DTOs;
using ServiceContracts.Enums;

namespace CRUDExample.Filters.ActionFilters
{
    public class PersonsListActionFilter(ILogger<PersonsListActionFilter> logger) : IActionFilter
    {
        public void OnActionExecuted(ActionExecutedContext context)
        {
            // After the action executes
            logger.LogInformation("{FilterName}: {MethodName} called.", nameof(PersonsListActionFilter), nameof(OnActionExecuted));

            PersonsController personsController = (PersonsController)context.Controller;
            IDictionary<string, object?>? parameters = context.HttpContext.Items["arguments"] as IDictionary<string, object?>;

            if (parameters != null)
            {
                if (parameters.ContainsKey("searchString"))
                {
                    personsController.ViewData["CurrentSearchString"] = Convert.ToString(parameters["searchString"]);
                }

                if (parameters.ContainsKey("searchBy"))
                {
                    personsController.ViewData["CurrentSearchBy"] = Convert.ToString(parameters["searchBy"]);
                }

                if (parameters.ContainsKey("sortBy"))
                {
                    personsController.ViewData["CurrentSortBy"] = Convert.ToString(parameters["sortBy"]);
                }
                else
                {
                    personsController.ViewData["CurrentSortBy"] = nameof(PersonResponse.PersonName);
                }

                if (parameters.ContainsKey("sortOrder"))
                {
                    personsController.ViewData["CurrentSortOrder"] = parameters["sortOrder"];
                }
                else
                {
                    personsController.ViewData["CurrentSortOrder"] = SortOrderOptions.ASC;
                }
            }

            personsController.ViewBag.SearchFields = new Dictionary<string, string>()
            {
                { nameof(PersonResponse.PersonName), "Person Name" },
                { nameof(PersonResponse.Email), "Email"  },
                { nameof(PersonResponse.DateOfBirth), "Date Of Birth"   },
                { nameof(PersonResponse.Gender), "Gender"   },
                { nameof(PersonResponse.Country), "Country"   },
                { nameof(PersonResponse.Address), "Address"  },
            };
        }

        public void OnActionExecuting(ActionExecutingContext context)
        {
            // Before the action executes
            context.HttpContext.Items["arguments"] = context.ActionArguments;

            logger.LogInformation("{FilterName}: {MethodName} called.", nameof(PersonsListActionFilter), nameof(OnActionExecuting));

            if (context.ActionArguments.ContainsKey("searchBy"))
            {
                var searchBy = context.ActionArguments["searchBy"] as string;

                // Validate the searchBy parameter value
                if (!string.IsNullOrEmpty(searchBy))
                {
                    var validSearchFields = new List<string>
                    {
                        nameof(PersonResponse.PersonName),
                        nameof(PersonResponse.Email),
                        nameof(PersonResponse.DateOfBirth),
                        nameof(PersonResponse.Gender),
                        nameof(PersonResponse.CountryID),
                        nameof(PersonResponse.Address),
                    };

                    // reset the searchBy to default if invalid
                    if (!validSearchFields.Any(x => x == searchBy))
                    {
                        logger.LogInformation("searchBy parameter is valid: {searchBy}", searchBy);
                        context.ActionArguments["searchBy"] = nameof(PersonResponse.PersonName);
                        logger.LogInformation("searchBy parameter modified to default: {searchBy}", nameof(PersonResponse.PersonName));
                    }
                }
            }
        }
    }
}
