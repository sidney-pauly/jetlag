namespace Smartin.Jetlag_Server.Models
{

    public class CaptureTheFlagTemplate_TeamModel
    {
        public string Name { get; set; } = "";

        public ColorModel Color { get; set; } = new();

    }

    public class CaptureTheFlagTemplate_FlagModel
    {
        public string Name { get; set; } = "";

        public double Lat { get; set; }

        public double Lng { get; set; }

        public Guid Team { get; set; }

        public ColorModel Color { get; set; }

    }

    public class CaptureTheFlagTemplate_TeamAreaModel
    {
        public string Name { get; set; } = "";

        public double[][] LatLons { get; set; } = new double[0][];

        public Guid Team { get; set; }

        public ColorModel Color { get; set; }
    }

    public class CaptureTheFlagTemplate_NeutralZoneModel
    {
        public string Name { get; set; } = "";

        public double Lat { get; set; }

        public double Lon { get; set; }

        public double Radius { get; set; }
    }

    /// <summary>
    /// A template for a capture the flag game
    /// </summary>
    public class CaptureTheFlag_TemplateModel
    {

        public Guid Id { get; set; } = Guid.NewGuid();

        public string Name { get; set; } = "";

        public Guid OwningUser { get; set; }

        public HashSet<Guid> Editors { get; set; } = new();

        public HashSet<Guid> Viewers { get; set; } = new();

        public Dictionary<Guid, CaptureTheFlagTemplate_TeamModel> Teams { get; set; } = new();

        public Dictionary<Guid, CaptureTheFlagTemplate_FlagModel> Flags { get; set; } = new();

        public Dictionary<Guid, CaptureTheFlagTemplate_TeamAreaModel> TeamAreas { get; set; } = new();

        public Dictionary<Guid, CaptureTheFlagTemplate_NeutralZoneModel> NeutralZones { get; set; } = new();

    }

}
