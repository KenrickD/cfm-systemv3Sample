
namespace CFMSystem.Models.View;
public class WorkRequestViewModel {
    public List<PropertyGroupModel> PropertyGroups { get; set; }
    public List<WRStatusModel> Status { get; set; }
    public List<WorkRequestResponseModel> WorkRequest { get; set; }
}

