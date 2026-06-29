using ConsultTechApp.Api.Dtos.Consultant;
using ConsultTechApp.Api.Dtos.Customer;

namespace ConsultTechApp.Api.Dtos.Mission;

public class MissionDto
{
    public Guid? Id { get; set; }

    public string Title { get; set; }

    public string Description { get; set; }

    public DateTime StartDate { get; set; }

    public DateTime? EndDate { get; set; }

    public decimal EstimatedBudget { get; set; }

    public CustomerDto Customer { get; set; }

    public List<ConsultantDto>? Consultants { get; set; }
        = null;
}
