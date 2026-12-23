using MongoDB.Bson.Serialization.Attributes;
using Smartin.Jetlag_Server.Models;
using Smartin.Jetlag_Server.Services.DataAccess.MongoDB.Serializer;

namespace Smartin.Jetlag_Server.Services.DataAccess.MongoDB
{
    public class MongoCaptureTheFlagTemplate_Team
    {
        public string Name { get; set; } = "";

        public MongoColorModel Color { get; set; } = new();

        public MongoCaptureTheFlagTemplate_Team() { }

        public MongoCaptureTheFlagTemplate_Team(CaptureTheFlagTemplate_TeamModel model)
        {
            Name = model.Name;
            Color = new(model.Color);
        }

        public CaptureTheFlagTemplate_TeamModel ToModel()
        {
            return new()
            {
                Name = Name,
                Color = Color.ToModel(),
            };
        }

    }

    public class MongoCaptureTheFlagTemplate_Flag
    {
        public string Name { get; set; } = "";

        public double Lat { get; set; }

        public double Lng { get; set; }

        public Guid Team { get; set; }

        public MongoColorModel Color { get; set; }

        public MongoCaptureTheFlagTemplate_Flag() { }

        public MongoCaptureTheFlagTemplate_Flag(CaptureTheFlagTemplate_FlagModel model)
        {
            Name = model.Name;
            Lat = model.Lat;
            Lng = model.Lng;
            Team = model.Team;
            Color = new(model.Color);
        }

        public CaptureTheFlagTemplate_FlagModel ToModel()
        {
            return new()
            {
                Name = Name,
                Lat = Lat,
                Lng = Lng,
                Team = Team,
                Color = Color.ToModel(),
            };
        }

    }

    public class MongoCaptureTheFlagTemplate_TeamArea
    {
        public string Name { get; set; } = "";

        public double[][] LatLons { get; set; } = new double[0][];

        public Guid Team { get; set; }

        public MongoColorModel Color {get; set;}

        public MongoCaptureTheFlagTemplate_TeamArea() { }

        public MongoCaptureTheFlagTemplate_TeamArea(CaptureTheFlagTemplate_TeamAreaModel model)
        {
            Name = model.Name;
            LatLons = model.LatLons;
            Team = model.Team;
            Color = new(model.Color);
        }

        public CaptureTheFlagTemplate_TeamAreaModel ToModel()
        {
            return new()
            {
                Name = Name,
                LatLons = LatLons,
                Team = Team,
                Color = Color.ToModel(),
            };
        }
    }

    public class MongoCaptureTheFlagTemplate_NeutralZone
    {
        public string Name { get; set; } = "";

        public double Lat { get; set; }

        public double Lon { get; set; }

        public double Radius { get; set; }

        public MongoCaptureTheFlagTemplate_NeutralZone() { }

        public MongoCaptureTheFlagTemplate_NeutralZone(CaptureTheFlagTemplate_NeutralZoneModel model)
        {
            Name = model.Name;
            Lat = model.Lat;
            Lon = model.Lon;
            Radius = model.Radius;
        }

        public CaptureTheFlagTemplate_NeutralZoneModel ToModel()
        {
            return new()
            {
                Name = Name,
                Lat = Lat,
                Lon = Lon,
                Radius = Radius
            };
        }
    }

    /// <summary>
    /// A template for a capture the flag game
    /// </summary>
    public class MongoCaptureTheFlag_Template
    {

        [BsonId]
        public Guid Id { get; set; } = Guid.NewGuid();

        public string Name { get; set; } = "";

        public Guid OwningUser { get; set; }

        [BsonSerializer(typeof(GuidDictionarySerializer<MongoCaptureTheFlagTemplate_Team>))]
        public Dictionary<Guid, MongoCaptureTheFlagTemplate_Team> Teams { get; set; } = new();

        [BsonSerializer(typeof(GuidDictionarySerializer<MongoCaptureTheFlagTemplate_Flag>))]
        public Dictionary<Guid, MongoCaptureTheFlagTemplate_Flag> Flags { get; set; } = new();

        [BsonSerializer(typeof(GuidDictionarySerializer<MongoCaptureTheFlagTemplate_TeamArea>))]
        public Dictionary<Guid, MongoCaptureTheFlagTemplate_TeamArea> TeamAreas { get; set; } = new();

        [BsonSerializer(typeof(GuidDictionarySerializer<MongoCaptureTheFlagTemplate_NeutralZone>))]
        public Dictionary<Guid, MongoCaptureTheFlagTemplate_NeutralZone> NeutralZones { get; set; } = new();

        public MongoCaptureTheFlag_Template() { }

        public MongoCaptureTheFlag_Template(CaptureTheFlag_TemplateModel model)
        {
            Id = model.Id;
            Name = model.Name;
            OwningUser = model.OwningUser;
            Teams = model.Teams.ToDictionary(k => k.Key, k => new MongoCaptureTheFlagTemplate_Team(k.Value));
            Flags = model.Flags.ToDictionary(k => k.Key, k => new MongoCaptureTheFlagTemplate_Flag(k.Value));
            TeamAreas = model.TeamAreas.ToDictionary(k => k.Key, k => new MongoCaptureTheFlagTemplate_TeamArea(k.Value));
            NeutralZones = model.NeutralZones.ToDictionary(k => k.Key, k => new MongoCaptureTheFlagTemplate_NeutralZone(k.Value));
        }

        public CaptureTheFlag_TemplateModel ToModel()
        {
            return new()
            {
                Id = Id,
                Name = Name,
                OwningUser = OwningUser,
                Teams = Teams.ToDictionary(p => p.Key, p => p.Value.ToModel()),
                Flags = Flags.ToDictionary(p => p.Key, p => p.Value.ToModel()),
                TeamAreas = TeamAreas.ToDictionary(p => p.Key, p => p.Value.ToModel()),
                NeutralZones = NeutralZones.ToDictionary(p => p.Key, p => p.Value.ToModel()),
            };
        }
    }
}
