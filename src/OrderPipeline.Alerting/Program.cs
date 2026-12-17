// Placeholder host. The real background worker is added in Step 5.
var builder = Host.CreateApplicationBuilder(args); 
// create a host builder which is a container that will run background services, read from Apps+Settings. 
// args - command line arguments
var host = builder.Build(); //turns the setup into a ready-to-run host.
host.Run(); // runs the program until terminated
