using TechnicalAssessment.Service.Extensions;
using TechnicalAssessment.Logging.Extensions;
using TechnicalAssessment.Workers;

var builder = Host.CreateApplicationBuilder(args);

builder.ConfigureLogging();

builder.Services.AddHttpClients(builder.Configuration);

builder.Services.AddServices();

builder.Services.AddHostedService<PatientNoteWorker>();

var host = builder.Build();
host.Run();
