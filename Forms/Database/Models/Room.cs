using Contracts.BindingModels;
using Contracts.ViewModels;
using DataModels.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Database.Models
{
    public class Room: IRoomModel
    {
        public int Id { get; private set; }

        [Required]
        public int Number { get; private set; }
        [Required]
        public bool Available { get; private set; }
        [Required]
        public int BuildingId { get; private set; }
        public string? Purpose { get; set; }
        public string? Category { get; set; }
        public double? TotalArea { get; set; }
        public double? EquipmentArea { get; set; }
        public int? NumberOfWorkstations { get; set; }
        public double? MaximumLoad { get; set; }
        public string? LightingType { get; set; }
        public double? Illuminance { get; set; }
        public string? VentilationSystem { get; set; }
        public string? HeatingSystem { get; set; }
        public string? TemperatureAndHumidity { get; set; }
        public string? WaterSupplySystem { get; set; }
        public string? SewageSystem { get; set; }
        public string? CentralizedPipelines { get; set; }
        public string? ElectricalProtectionSystem { get; set; }
        public string? AlarmSystem { get; set; }
        public string? ProtectiveEquipment { get; set; }
        public string? FireExtinguishingSystem { get; set; }
        public string? FirstAidKit { get; set; }
        public string? ImageString { get; set; }

        [ForeignKey("RoomId")]
        public virtual List<RoomTechnic> RoomTechnics { get; set; } = new();
        [ForeignKey("RoomId")]
        public virtual List<History> Histories { get; set; } = new();
        [ForeignKey("RoomId")]
        public virtual List<Lesson> Lessons { get; set; } = new();
        public virtual Building Building { get; set; }

        public static Room? Create(UniversityDatabase context ,RoomBindingModel model)
        {
            if (model == null) return null;

            return new Room()
            {
                Id = model.Id,
                Number = model.Number,
                Available = model.Available,
                BuildingId = model.BuildingId,

                Purpose = model.Purpose,
                Category = model.Category,
                TotalArea = model.TotalArea,
                EquipmentArea = model.EquipmentArea,
                NumberOfWorkstations = model.NumberOfWorkstations,
                MaximumLoad = model.MaximumLoad,
                LightingType = model.LightingType,
                Illuminance = model.Illuminance,
                VentilationSystem = model.VentilationSystem,
                HeatingSystem = model.HeatingSystem,
                TemperatureAndHumidity = model.TemperatureAndHumidity,
                WaterSupplySystem = model.WaterSupplySystem,
                SewageSystem = model.SewageSystem,
                CentralizedPipelines = model.CentralizedPipelines,
                ElectricalProtectionSystem = model.ElectricalProtectionSystem,
                AlarmSystem = model.AlarmSystem,
                ProtectiveEquipment = model.ProtectiveEquipment,
                FireExtinguishingSystem = model.FireExtinguishingSystem,
                FirstAidKit = model.FirstAidKit,

                ImageString = model.ImageString,


                Building = context.Buildings.FirstOrDefault(b => b.Id == model.BuildingId)
            };
        }

        public void Update(UniversityDatabase context, RoomBindingModel model)
        {
            if (model == null) return;

            Number = model.Number;
            Available = model.Available;
            BuildingId = model.BuildingId; //TODO Это нормально обновлять корпус у аудитории??
            Building = context.Buildings.FirstOrDefault(b => b.Id == model.BuildingId);

            Purpose = model.Purpose;
            Category = model.Category;
            TotalArea = model.TotalArea;
            EquipmentArea = model.EquipmentArea;
            NumberOfWorkstations = model.NumberOfWorkstations;
            MaximumLoad = model.MaximumLoad;
            LightingType = model.LightingType;
            Illuminance = model.Illuminance;
            VentilationSystem = model.VentilationSystem;
            HeatingSystem = model.HeatingSystem;
            TemperatureAndHumidity = model.TemperatureAndHumidity;
            WaterSupplySystem = model.WaterSupplySystem;
            SewageSystem = model.SewageSystem;
            CentralizedPipelines = model.CentralizedPipelines;
            ElectricalProtectionSystem = model.ElectricalProtectionSystem;
            AlarmSystem = model.AlarmSystem;
            ProtectiveEquipment = model.ProtectiveEquipment;
            FireExtinguishingSystem = model.FireExtinguishingSystem;
            FirstAidKit = model.FirstAidKit;

            ImageString = model.ImageString;
        }

        public RoomViewModel GetViewModel => new()
        {
            Id = Id,
            Number = Number,
            Available = Available,
            BuildingId = BuildingId,
            BuildingNumber = Building.Number,

            Purpose = Purpose,
            Category = Category,
            TotalArea = TotalArea,
            EquipmentArea = EquipmentArea,
            NumberOfWorkstations = NumberOfWorkstations,
            MaximumLoad = MaximumLoad,
            LightingType = LightingType,
            Illuminance = Illuminance,
            VentilationSystem = VentilationSystem,
            HeatingSystem = HeatingSystem,
            TemperatureAndHumidity = TemperatureAndHumidity,
            WaterSupplySystem = WaterSupplySystem,
            SewageSystem = SewageSystem,
            CentralizedPipelines = CentralizedPipelines,
            ElectricalProtectionSystem = ElectricalProtectionSystem,
            AlarmSystem = AlarmSystem,
            ProtectiveEquipment = ProtectiveEquipment,
            FireExtinguishingSystem = FireExtinguishingSystem,
            FirstAidKit = FirstAidKit,

            ImageString = ImageString,
        };
    }
}
