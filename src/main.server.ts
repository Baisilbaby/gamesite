import { BootstrapContext, bootstrapApplication } from '@angular/platform-browser';
// import { AdminComponent } from './app/admin/admin.component';
import { AppComponent } from './app/app.component';
import { config } from './app/app.config.server';

const bootstrap = (context: BootstrapContext) =>
    bootstrapApplication(AppComponent, config, context);

export default bootstrap;
