using GAM106_ASM_01;

ApplicationConfiguration.Initialize();

DatabaseInitializer.Initialize();

if (args.Contains("--init-db")) return;

Application.Run(new MainMenuForm());
