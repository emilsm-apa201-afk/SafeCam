using SafeCam.Models.Base;
namespace SafeCam.Models;

public class Designation : BaseEntity
{
    public string Name { get; set; }

    //navigation property
    public List<Worker> Workers { get; set; } = new List<Worker>();
}
