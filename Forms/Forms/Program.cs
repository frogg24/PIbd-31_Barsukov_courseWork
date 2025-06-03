using BusinessLogic;
using Contracts.BusinesLogicContracts;
using Contracts.StorageContracts;
using Database.Implements;
using Microsoft.Extensions.DependencyInjection;
using PdfSharp.Fonts;

namespace Forms
{
    internal static class Program
    {
        private static ServiceProvider? _serviceProvider;
        public static ServiceProvider? ServiceProvider => _serviceProvider;
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            var services = new ServiceCollection();
            ConfigureServices(services);
            _serviceProvider = services.BuildServiceProvider();
            Application.Run(_serviceProvider.GetRequiredService<FormMain>());
            GlobalFontSettings.UseWindowsFontsUnderWindows = true;
        }

        private static void ConfigureServices(ServiceCollection services)
        {
            //services.AddLogging(option =>
            //{
            //    option.SetMinimumLevel(LogLevel.Information);
            //    option.AddNLog("nlog.config");
            //});
            services.AddTransient<IBuildingStorage, BuildingStorage>();
            services.AddTransient<IGroupStorage, GroupStorage>();
            services.AddTransient<IDepartmentStorage, DepartmentStorage>();
            services.AddTransient<IHistoryStorage, HistoryStorage>();
            services.AddTransient<ILessonStorage, LessonStorage>();
            services.AddTransient<ILessonGroupStorage, LessonGroupStorage>();
            services.AddTransient<IRoomStorage, RoomStorage>();
            services.AddTransient<IRoomTechnicStorage, RoomTechnicStorage>();
            services.AddTransient<ISubjectStorage, SubjectStorage>();
            services.AddTransient<ITechnicStorage, TechnicStorage>();

            services.AddTransient<IBuildingLogic, BuildingLogic>();
            services.AddTransient<IGroupLogic, GroupLogic>();
            services.AddTransient<IDepartmentLogic, DepartmentLogic>();
            services.AddTransient<IHistoryLogic, HistoryLogic>();
            services.AddTransient<ILessonLogic, LessonLogic>();
            services.AddTransient<ILessonGroupLogic, LessonGroupLogic>();
            services.AddTransient<IRoomLogic, RoomLogic>();
            services.AddTransient<IRoomTechnicLogic, RoomTechnicLogic>();
            services.AddTransient<ISubjectLogic, SubjectLogic>();
            services.AddTransient<ITechnicLogic, TechnicLogic>();

            services.AddTransient<IReportLogic, ReportLogic>();

            services.AddTransient<FormBuildings>();
            services.AddTransient<FormBuilding>();

            services.AddTransient<FormDepartment>();
            services.AddTransient<FormDepartments>();

            services.AddTransient<FormTechnic>();
            services.AddTransient<FormTechnics>();

            services.AddTransient<FormSubject>();
            services.AddTransient<FormSubjects>();
            
            services.AddTransient<FormGroup>();
            services.AddTransient<FormGroups>();

            services.AddTransient<FormRoom>();
            services.AddTransient<FormRooms>();
            services.AddTransient<FormRoomTechnics>();
            services.AddTransient<FormRoomTechnic>();

            services.AddTransient<FormHistory>();
            services.AddTransient<FormRepair>();
            services.AddTransient<FormSigns>();

            services.AddTransient<FormMain>();
        }
    }
}