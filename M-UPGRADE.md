# M-UPGRADE

## Job
- Application: Contos university check
- Component: Test dotnet new
- Stack: ASP.NET MVC
- Build tool: MSBuild (now dotnet SDK)
- Current version: ASP.NET MVC 5.2.3 on .NET Framework 4.5.2
- Target version: ASP.NET Core MVC on .NET 10.0

## Analysis summary
- totalIssues: 84
- criticalIssues: 7
- highIssues: 45
- mediumIssues: 14
- lowIssues: 18
- estimatedEffort: 40-70 hours
- migrationComplexity: Medium
- deprecatedApisFound: 30
- breakingChanges: 62
- compatibilityScore: 25

## Analysis issues

- **issue-1** [critical] (mvc-migration) Legacy .NET Framework 4.5.2 web application project - `ContosoUniversity/ContosoUniversity.csproj` line 18
  - Description: The project is an old-style csproj with TargetFrameworkVersion v4.5.2 and OutputType Library, which dotnet build for net10.0 cannot build or run as a web app.
  - Remediation: Replace the old-style project file with an SDK-style Microsoft.NET.Sdk.Web project targeting net10.0 (TargetFramework net10.0, OutputType Exe by SDK default) and remove ProjectTypeGuids, the explicit Compile and Content item lists and the HintPath references, and add PackageReference items for EntityFramework 6.5.x and System.Data.SqlClient, and keep ContosoUniversity.sln pointing at the converted project.
- **issue-2** [high] (package-compatibility) Imports of packages-folder build props and EnsureNuGetPackageBuildImports target - `ContosoUniversity/ContosoUniversity.csproj` line 3
  - Description: The project imports .props files from ..\packages\ that no longer exist after the move to PackageReference, so the build stops with the missing-file Error of the EnsureNuGetPackageBuildImports target.
  - Remediation: Delete the Import lines for Microsoft.CodeDom.Providers.DotNetCompilerPlatform.props (line 3) and Microsoft.Net.Compilers.props (line 4) and the EnsureNuGetPackageBuildImports target with its two Error checks (lines 325-332), since the SDK-style project uses the SDK compiler.
- **issue-3** [medium] (mvc-migration) WebApplication.targets import and AspNetCompiler target - `ContosoUniversity/ContosoUniversity.csproj` line 303
  - Description: Microsoft.WebApplication.targets and the AspNetCompiler task belong to the .NET Framework web project system and do not exist for an SDK-style net10.0 project.
  - Remediation: Remove the Microsoft.WebApplication.targets imports (lines 303-304), the MvcBuildViews AspNetCompiler target and the ProjectExtensions WebProjectProperties block, and put the launch port in Properties/launchSettings.json.
- **issue-4** [critical] (package-compatibility) Microsoft.AspNet.Mvc 5.2.3 has no .NET 10 build - `ContosoUniversity/packages.config` line 15
  - Description: System.Web.Mvc is built only for .NET Framework and cannot be restored or loaded on net10.0.
  - Remediation: Remove the Microsoft.AspNet.Mvc 5.2.3 package and its System.Web.Mvc HintPath reference (csproj line 96) and use the Microsoft.AspNetCore.Mvc types from the Microsoft.NET.Sdk.Web shared framework, with builder.Services.AddControllersWithViews() in Program.cs.
- **issue-5** [critical] (package-compatibility) Microsoft.AspNet.Razor 3.2.3 has no .NET 10 build - `ContosoUniversity/packages.config` line 16
  - Description: System.Web.Razor is a .NET Framework only assembly and does not restore for net10.0.
  - Remediation: Remove the Microsoft.AspNet.Razor 3.2.3 package and the System.Web.Razor reference; Razor is part of the ASP.NET Core shared framework.
- **issue-6** [critical] (package-compatibility) Microsoft.AspNet.WebPages 3.2.3 has no .NET 10 build - `ContosoUniversity/packages.config` line 18
  - Description: System.Web.WebPages and System.Web.Helpers are .NET Framework only and do not restore for net10.0.
  - Remediation: Remove the Microsoft.AspNet.WebPages 3.2.3 package (System.Web.WebPages, System.Web.Helpers, WebPages.Deployment, WebPages.Razor references) and the webpages:* appSettings; use ASP.NET Core Razor views.
- **issue-7** [critical] (system-web) Microsoft.AspNet.Web.Optimization (System.Web.Optimization) has no .NET 10 build - `ContosoUniversity/packages.config` line 17
  - Description: System.Web.Optimization depends on System.Web and does not exist on net10.0, so BundleConfig, Scripts.Render and Styles.Render cannot compile.
  - Remediation: Remove Microsoft.AspNet.Web.Optimization 1.1.3 and replace the bundles with plain script and link tags for files under wwwroot (or LigerShark.WebOptimizer.Core at the same URLs).
- **issue-8** [high] (package-compatibility) Microsoft.Web.Infrastructure has no .NET 10 build - `ContosoUniversity/packages.config` line 22
  - Description: The package is built for .NET Framework only and does not restore for net10.0.
  - Remediation: Remove the Microsoft.Web.Infrastructure 1.0.0.0 package and its HintPath reference (csproj line 89); it only supports System.Web page registration.
- **issue-9** [high] (package-compatibility) WebGrease 1.5.2 has no .NET 10 build - `ContosoUniversity/packages.config` line 28
  - Description: WebGrease is a .NET Framework only minifier and does not restore for net10.0.
  - Remediation: Remove the WebGrease 1.5.2 package and its HintPath reference; it only served System.Web.Optimization.
- **issue-10** [high] (package-compatibility) Antlr 3.4.1.9004 has no .NET 10 build - `ContosoUniversity/packages.config` line 3
  - Description: Antlr3.Runtime in this package is built for .NET Framework only and does not restore for net10.0.
  - Remediation: Remove the Antlr 3.4.1.9004 package and its Antlr3.Runtime HintPath reference; it only served WebGrease.
- **issue-11** [medium] (package-compatibility) DotNetCompilerPlatform build-only package - `ContosoUniversity/packages.config` line 19
  - Description: The package supplies the legacy CodeDom compiler for ASP.NET view compilation and its props import fails the build on net10.0.
  - Remediation: Remove the Microsoft.CodeDom.Providers.DotNetCompilerPlatform 1.0.3 package, its reference, and the system.codedom section of web.config; it is a build-only package for the old compiler.
- **issue-12** [medium] (package-compatibility) Microsoft.Net.Compilers 1.3.2 compiler package - `ContosoUniversity/packages.config` line 21
  - Description: The package replaces the compiler with a C# 6 era Roslyn that cannot build net10.0 code.
  - Remediation: Remove the Microsoft.Net.Compilers 1.3.2 package; the .NET 10 SDK compiler replaces it.
- **issue-13** [high] (package-compatibility) Application Insights Web SDK 2.2.0 is System.Web based - `ContosoUniversity/packages.config` line 12
  - Description: Microsoft.ApplicationInsights.Web and its net45 companion packages depend on System.Web and the ApplicationInsightsHttpModule and have no net10.0 build.
  - Remediation: Remove the Microsoft.ApplicationInsights.Web 2.2.0 package set (Agent.Intercept, DependencyCollector, PerfCounterCollector, WindowsServer, WindowsServer.TelemetryChannel, packages.config lines 8-14) and add Microsoft.ApplicationInsights.AspNetCore with builder.Services.AddApplicationInsightsTelemetry() in Program.cs and the connection string in appsettings.json.
- **issue-14** [high] (package-compatibility) EntityFramework 6.1.3 has no .NET 10 build - `ContosoUniversity/packages.config` line 5
  - Description: EntityFramework 6.1.3 is built for .NET Framework only and does not load on net10.0; only 6.5.x runs on modern .NET.
  - Remediation: Change the EntityFramework package from 6.1.3 to 6.5.1 as a PackageReference and remove the net45 HintPath references to EntityFramework.dll and EntityFramework.SqlServer.dll (csproj lines 49-53); keep the EF6 code, DbContext and migrations as they are.
- **issue-15** [high] (package-compatibility) PagedList 1.17.0.0 has no .NET 10 build - `ContosoUniversity/packages.config` line 25
  - Description: PagedList 1.17 ships only a net40 assembly (HintPath lib\net40), so it does not restore for net10.0 and the IPagedList and ToPagedList calls cannot compile.
  - Remediation: Replace PagedList 1.17.0.0 (net40 only) with X.PagedList 10.x or newer, a .NET Standard build with the same IPagedList and ToPagedList(pageNumber, pageSize) API, and change the using in the controller and view.
- **issue-16** [high] (package-compatibility) PagedList.Mvc 4.5.0.0 depends on System.Web.Mvc - `ContosoUniversity/packages.config` line 26
  - Description: PagedList.Mvc is a net40 assembly bound to System.Web.Mvc HtmlHelper and does not load on ASP.NET Core.
  - Remediation: Replace PagedList.Mvc 4.5.0.0, which is built on System.Web.Mvc, with X.PagedList.Mvc.Core (a .NET 10 compatible build) and keep Html.PagedListPager at the same URLs.
- **issue-17** [low] (package-compatibility) bootstrap 3.0.0 NuGet content package - `ContosoUniversity/packages.config` line 4
  - Description: The NuGet content package files are not placed into the project by PackageReference, so Content/ and Scripts/ files must be moved to wwwroot by hand.
  - Remediation: Stop restoring bootstrap 3.0.0 through NuGet and copy its files into wwwroot/css, wwwroot/js and wwwroot/fonts (or LibMan) at the same version 3.0.0.
- **issue-18** [low] (package-compatibility) jQuery 1.10.2 NuGet content package - `ContosoUniversity/packages.config` line 6
  - Description: The package only delivers script files that must exist under wwwroot to be served.
  - Remediation: Copy jquery-1.10.2.js and its min file into wwwroot/js and reference them with script tags at version 1.10.2; do not change the version.
- **issue-19** [low] (package-compatibility) jQuery.Validation 1.11.1 NuGet content package - `ContosoUniversity/packages.config` line 7
  - Description: The validation scripts must be under wwwroot to be served.
  - Remediation: Copy jquery.validate.js and its min file into wwwroot/js at version 1.11.1.
- **issue-20** [low] (package-compatibility) Microsoft.jQuery.Unobtrusive.Validation 3.2.3 NuGet content package - `ContosoUniversity/packages.config` line 20
  - Description: The unobtrusive validation scripts must be under wwwroot to be served; the package itself has no managed build for net10.0.
  - Remediation: Copy jquery.validate.unobtrusive.js and its min file into wwwroot/js at version 3.2.3.
- **issue-21** [low] (package-compatibility) Modernizr 2.6.2 NuGet content package - `ContosoUniversity/packages.config` line 23
  - Description: The script must be under wwwroot to be served.
  - Remediation: Copy modernizr-2.6.2.js into wwwroot/js at version 2.6.2 and reference it with a script tag.
- **issue-22** [low] (package-compatibility) Respond 1.2.0 NuGet content package - `ContosoUniversity/packages.config` line 27
  - Description: The script must be under wwwroot to be served.
  - Remediation: Copy respond.js and respond.min.js into wwwroot/js at version 1.2.0.
- **issue-23** [critical] (mvc-migration) Global.asax application file - `ContosoUniversity/Global.asax` line 5
  - Description: ASP.NET Core does not process Global.asax (<%@ Application ... %>), so no startup code runs.
  - Remediation: Delete Global.asax and create Program.cs with WebApplication.CreateBuilder, AddControllersWithViews, UseStaticFiles, UseRouting and MapControllerRoute, which take over Global.asax.cs.
- **issue-24** [critical] (system-web) MvcApplication : System.Web.HttpApplication with Application_Start - `ContosoUniversity/Global.asax.cs` line 8
  - Description: HttpApplication, AreaRegistration, GlobalFilters, RouteTable, BundleTable and the System.Web.Routing namespace do not exist on net10.0, so Global.asax.cs does not compile.
  - Remediation: Delete the MvcApplication class (System.Web.HttpApplication) and move Application_Start to Program.cs: AddControllersWithViews() and MapControllerRoute for RouteConfig, the exception handler for FilterConfig, static files for BundleConfig, and DbInterception.Add(new SchoolInterceptorTransientErrors()) and DbInterception.Add(new SchoolInterceptorLogging()) run once at startup before the first SchoolContext use; AreaRegistration.RegisterAllAreas is dropped (the project has no Areas folder).
- **issue-25** [high] (system-web) BundleConfig uses System.Web.Optimization - `ContosoUniversity/App_Start/BundleConfig.cs` line 9
  - Description: ScriptBundle, StyleBundle and BundleCollection come from System.Web.Optimization, which does not exist on net10.0.
  - Remediation: Delete BundleConfig.cs and write the files of its bundles as script and link tags in _Layout: ~/bundles/jquery = jquery-1.10.2.js, ~/bundles/jqueryval = jquery.validate*.js, ~/bundles/modernizr = modernizr-2.6.2.js, ~/bundles/bootstrap = bootstrap.js and respond.js, ~/Content/css = bootstrap.css and site.css, all served from wwwroot.
- **issue-26** [medium] (mvc-migration) FilterConfig registers System.Web.Mvc.HandleErrorAttribute - `ContosoUniversity/App_Start/FilterConfig.cs` line 10
  - Description: GlobalFilterCollection and HandleErrorAttribute are System.Web.Mvc types that do not exist in ASP.NET Core.
  - Remediation: Delete FilterConfig.cs and replace the global HandleErrorAttribute with app.UseExceptionHandler("/Home/Error") (and a matching Error action and view) or an IExceptionFilter added in AddControllersWithViews(o => o.Filters.Add(...)).
- **issue-27** [high] (mvc-migration) RouteConfig default route with UrlParameter.Optional - `ContosoUniversity/App_Start/RouteConfig.cs` line 16
  - Description: RouteCollection, MapRoute and UrlParameter.Optional are System.Web.Routing and System.Web.Mvc types that do not exist in ASP.NET Core.
  - Remediation: Delete RouteConfig.cs and in Program.cs call app.MapControllerRoute(name: "Default", pattern: "{controller=Home}/{action=Index}/{id?}"), keeping the same URLs.
- **issue-28** [low] (mvc-migration) IgnoreRoute for .axd resources - `ContosoUniversity/App_Start/RouteConfig.cs` line 14
  - Description: RouteCollection.IgnoreRoute does not exist in ASP.NET Core and the axd handlers it protected are gone.
  - Remediation: Remove routes.IgnoreRoute for {resource}.axd; ASP.NET Core has no .axd handlers, so no replacement is needed.
- **issue-29** [high] (mvc-migration) StudentsController uses System.Web.Mvc - `ContosoUniversity/Controllers/StudentsController.cs` line 8
  - Description: System.Web.Mvc.Controller, ActionResult and the System.Web namespace types do not exist on net10.0.
  - Remediation: Replace using System.Web.Mvc with using Microsoft.AspNetCore.Mvc and Microsoft.AspNetCore.Mvc.Rendering (SelectList), change the ActionResult return types to IActionResult, and inject SchoolContext through the constructor registered with AddScoped (or keep new SchoolContext()).
- **issue-30** [high] (mvc-migration) CourseController uses System.Web.Mvc - `ContosoUniversity/Controllers/CourseController.cs` line 8
  - Description: System.Web.Mvc.Controller, ActionResult and SelectList do not exist on net10.0.
  - Remediation: Replace using System.Web.Mvc with using Microsoft.AspNetCore.Mvc and Microsoft.AspNetCore.Mvc.Rendering (SelectList), change ActionResult to IActionResult.
- **issue-31** [high] (mvc-migration) InstructorController uses System.Web.Mvc - `ContosoUniversity/Controllers/InstructorController.cs` line 8
  - Description: System.Web.Mvc.Controller, ActionResult and SelectList do not exist on net10.0.
  - Remediation: Replace using System.Web.Mvc with using Microsoft.AspNetCore.Mvc and Microsoft.AspNetCore.Mvc.Rendering (SelectList), change ActionResult to IActionResult.
- **issue-32** [high] (mvc-migration) HomeController uses System.Web.Mvc - `ContosoUniversity/Controllers/HomeController.cs` line 7
  - Description: System.Web.Mvc.Controller and ActionResult do not exist on net10.0.
  - Remediation: Replace using System.Web.Mvc with using Microsoft.AspNetCore.Mvc and change ActionResult to IActionResult.
- **issue-33** [high] (mvc-migration) HttpStatusCodeResult and HttpNotFound in Students Details (lines 73 and 78) - `ContosoUniversity/Controllers/StudentsController.cs` line 73
  - Description: HttpStatusCodeResult and Controller.HttpNotFound do not exist in ASP.NET Core, so the action does not compile.
  - Remediation: Change new HttpStatusCodeResult(HttpStatusCode.BadRequest) to BadRequest() or StatusCode(400), and HttpNotFound() to NotFound().
- **issue-34** [high] (mvc-migration) HttpStatusCodeResult and HttpNotFound in Students Edit GET (lines 120 and 125) - `ContosoUniversity/Controllers/StudentsController.cs` line 120
  - Description: HttpStatusCodeResult and Controller.HttpNotFound do not exist in ASP.NET Core, so the action does not compile.
  - Remediation: Change new HttpStatusCodeResult(HttpStatusCode.BadRequest) to BadRequest(), and HttpNotFound() to NotFound().
- **issue-35** [high] (mvc-migration) HttpStatusCodeResult in Students EditPost - `ContosoUniversity/Controllers/StudentsController.cs` line 139
  - Description: HttpStatusCodeResult does not exist in ASP.NET Core, so the action does not compile.
  - Remediation: Change new HttpStatusCodeResult(HttpStatusCode.BadRequest) to BadRequest().
- **issue-36** [high] (mvc-migration) TryUpdateModel with string[] include list - `ContosoUniversity/Controllers/StudentsController.cs` line 142
  - Description: Controller.TryUpdateModel(model, prefix, string[]) does not exist in ASP.NET Core, which has the async TryUpdateModelAsync with include expressions.
  - Remediation: Make EditPost async Task<IActionResult> and call await TryUpdateModelAsync(studentToUpdate, "", s => s.LastName, s => s.FirstMidName, s => s.EnrollmentDate), keeping the same posted field names.
- **issue-37** [high] (mvc-migration) HttpStatusCodeResult and HttpNotFound in Students Delete GET (lines 165 and 174) - `ContosoUniversity/Controllers/StudentsController.cs` line 165
  - Description: HttpStatusCodeResult and Controller.HttpNotFound do not exist in ASP.NET Core, so the action does not compile.
  - Remediation: Change new HttpStatusCodeResult(HttpStatusCode.BadRequest) to BadRequest(), and HttpNotFound() to NotFound().
- **issue-38** [high] (mvc-migration) HttpStatusCodeResult and HttpNotFound in Course Details (lines 30 and 35) - `ContosoUniversity/Controllers/CourseController.cs` line 30
  - Description: HttpStatusCodeResult and Controller.HttpNotFound do not exist in ASP.NET Core, so the action does not compile.
  - Remediation: Change new HttpStatusCodeResult(HttpStatusCode.BadRequest) to BadRequest(), and HttpNotFound() to NotFound().
- **issue-39** [high] (mvc-migration) HttpStatusCodeResult and HttpNotFound in Course Edit GET (lines 70 and 75) - `ContosoUniversity/Controllers/CourseController.cs` line 70
  - Description: HttpStatusCodeResult and Controller.HttpNotFound do not exist in ASP.NET Core, so the action does not compile.
  - Remediation: Change new HttpStatusCodeResult(HttpStatusCode.BadRequest) to BadRequest(), and HttpNotFound() to NotFound().
- **issue-40** [high] (mvc-migration) HttpStatusCodeResult and HttpNotFound in Course Delete GET (lines 103 and 108) - `ContosoUniversity/Controllers/CourseController.cs` line 103
  - Description: HttpStatusCodeResult and Controller.HttpNotFound do not exist in ASP.NET Core, so the action does not compile.
  - Remediation: Change new HttpStatusCodeResult(HttpStatusCode.BadRequest) to BadRequest(), and HttpNotFound() to NotFound().
- **issue-41** [high] (mvc-migration) HttpStatusCodeResult and HttpNotFound in Instructor Details (lines 60 and 65) - `ContosoUniversity/Controllers/InstructorController.cs` line 60
  - Description: HttpStatusCodeResult and Controller.HttpNotFound do not exist in ASP.NET Core, so the action does not compile.
  - Remediation: Change new HttpStatusCodeResult(HttpStatusCode.BadRequest) to BadRequest(), and HttpNotFound() to NotFound().
- **issue-42** [high] (mvc-migration) HttpStatusCodeResult and HttpNotFound in Instructor Edit GET (lines 100 and 105) - `ContosoUniversity/Controllers/InstructorController.cs` line 100
  - Description: HttpStatusCodeResult and Controller.HttpNotFound do not exist in ASP.NET Core, so the action does not compile.
  - Remediation: Change new HttpStatusCodeResult(HttpStatusCode.BadRequest) to BadRequest(), and HttpNotFound() to NotFound().
- **issue-43** [high] (mvc-migration) HttpStatusCodeResult and HttpNotFound in Instructor Delete GET (lines 133 and 138) - `ContosoUniversity/Controllers/InstructorController.cs` line 133
  - Description: HttpStatusCodeResult and Controller.HttpNotFound do not exist in ASP.NET Core, so the action does not compile.
  - Remediation: Change new HttpStatusCodeResult(HttpStatusCode.BadRequest) to BadRequest(), and HttpNotFound() to NotFound().
- **issue-44** [high] (mvc-migration) Bind(Include = ...) in Course Create - `ContosoUniversity/Controllers/CourseController.cs` line 52
  - Description: ASP.NET Core BindAttribute has no Include property; its constructor takes the field list.
  - Remediation: Change [Bind(Include = "CourseID,Title,Credits,DepartmentID")] to [Bind("CourseID,Title,Credits,DepartmentID")] (Microsoft.AspNetCore.Mvc), keeping the same field names.
- **issue-45** [high] (mvc-migration) Bind(Include = ...) in Course Edit - `ContosoUniversity/Controllers/CourseController.cs` line 86
  - Description: ASP.NET Core BindAttribute has no Include property; its constructor takes the field list.
  - Remediation: Change [Bind(Include = "CourseID,Title,Credits,DepartmentID")] to [Bind("CourseID,Title,Credits,DepartmentID")].
- **issue-46** [high] (mvc-migration) Bind(Include = ...) in Instructor Create - `ContosoUniversity/Controllers/InstructorController.cs` line 82
  - Description: ASP.NET Core BindAttribute has no Include property; its constructor takes the field list.
  - Remediation: Change [Bind(Include = "ID,LastName,FirstMidName,HireDate")] to [Bind("ID,LastName,FirstMidName,HireDate")].
- **issue-47** [high] (mvc-migration) Bind(Include = ...) in Instructor Edit - `ContosoUniversity/Controllers/InstructorController.cs` line 116
  - Description: ASP.NET Core BindAttribute has no Include property; its constructor takes the field list.
  - Remediation: Change [Bind(Include = "ID,LastName,FirstMidName,HireDate")] to [Bind("ID,LastName,FirstMidName,HireDate")].
- **issue-48** [high] (mvc-migration) Bind(Include = ...) in Students Create - `ContosoUniversity/Controllers/StudentsController.cs` line 94
  - Description: ASP.NET Core BindAttribute has no Include property; its constructor takes the field list.
  - Remediation: Change [Bind(Include = "LastName,FirstMidName,EnrollmentDate")] to [Bind("LastName,FirstMidName,EnrollmentDate")].
- **issue-49** [high] (package-compatibility) ToPagedList from the PagedList net40 package - `ContosoUniversity/Controllers/StudentsController.cs` line 65
  - Description: The PagedList assembly has no .NET 10 build, so using PagedList and ToPagedList do not compile.
  - Remediation: Replace using PagedList with using X.PagedList (version with netstandard build) and keep students.ToPagedList(pageNumber, pageSize), then the view model type IPagedList<Student> changes namespace accordingly.
- **issue-50** [low] (mvc-migration) Controller.Dispose(bool) override in CourseController - `ContosoUniversity/Controllers/CourseController.cs` line 124
  - Description: ASP.NET Core Controller has no virtual Dispose(bool), so the override and base.Dispose(disposing) call do not compile.
  - Remediation: Remove the Dispose(bool) override, which has no base method on the ASP.NET Core Controller, and either implement IDisposable on the controller or inject SchoolContext as a scoped service so the container disposes it.
- **issue-51** [low] (mvc-migration) Controller.Dispose(bool) override in HomeController - `ContosoUniversity/Controllers/HomeController.cs` line 41
  - Description: ASP.NET Core Controller has no virtual Dispose(bool), so the override and base.Dispose(disposing) call do not compile.
  - Remediation: Remove the Dispose(bool) override and let a scoped SchoolContext be disposed by the container, or implement IDisposable on the controller.
- **issue-52** [low] (mvc-migration) Controller.Dispose(bool) override in InstructorController - `ContosoUniversity/Controllers/InstructorController.cs` line 154
  - Description: ASP.NET Core Controller has no virtual Dispose(bool), so the override and base.Dispose(disposing) call do not compile.
  - Remediation: Remove the Dispose(bool) override and let a scoped SchoolContext be disposed by the container, or implement IDisposable on the controller.
- **issue-53** [low] (mvc-migration) Controller.Dispose(bool) override in StudentsController - `ContosoUniversity/Controllers/StudentsController.cs` line 203
  - Description: ASP.NET Core Controller has no virtual Dispose(bool), so the override and base.Dispose(disposing) call do not compile.
  - Remediation: Remove the Dispose(bool) override and let a scoped SchoolContext be disposed by the container, or implement IDisposable on the controller.
- **issue-54** [high] (system-web) Scripts.Render modernizr bundle in _Layout - `ContosoUniversity/Views/Shared/_Layout.cshtml` line 8
  - Description: The Scripts helper comes from System.Web.Optimization, so the view does not compile on ASP.NET Core.
  - Remediation: Replace @Scripts.Render("~/bundles/modernizr") with <script src="~/js/modernizr-2.6.2.js"></script> (file moved to wwwroot/js).
- **issue-55** [high] (system-web) Scripts.Render jquery bundle in _Layout - `ContosoUniversity/Views/Shared/_Layout.cshtml` line 41
  - Description: The Scripts helper comes from System.Web.Optimization, so the view does not compile on ASP.NET Core.
  - Remediation: Replace @Scripts.Render("~/bundles/jquery") with <script src="~/js/jquery-1.10.2.js"></script>.
- **issue-56** [high] (system-web) Scripts.Render bootstrap bundle in _Layout - `ContosoUniversity/Views/Shared/_Layout.cshtml` line 42
  - Description: The Scripts helper comes from System.Web.Optimization, so the view does not compile on ASP.NET Core.
  - Remediation: Replace @Scripts.Render("~/bundles/bootstrap") with script tags for ~/js/bootstrap.js and ~/js/respond.js.
- **issue-57** [high] (system-web) Scripts.Render jqueryval bundle in Course Create - `ContosoUniversity/Views/Course/Create.cshtml` line 63
  - Description: The Scripts helper comes from System.Web.Optimization, so the view does not compile on ASP.NET Core.
  - Remediation: Replace @Scripts.Render("~/bundles/jqueryval") with script tags for ~/js/jquery.validate.js and ~/js/jquery.validate.unobtrusive.js.
- **issue-58** [high] (system-web) Scripts.Render jqueryval bundle in Course Edit - `ContosoUniversity/Views/Course/Edit.cshtml` line 57
  - Description: The Scripts helper comes from System.Web.Optimization, so the view does not compile on ASP.NET Core.
  - Remediation: Replace @Scripts.Render("~/bundles/jqueryval") with script tags for ~/js/jquery.validate.js and ~/js/jquery.validate.unobtrusive.js.
- **issue-59** [high] (system-web) Scripts.Render jqueryval bundle in Instructor Create - `ContosoUniversity/Views/Instructor/Create.cshtml` line 55
  - Description: The Scripts helper comes from System.Web.Optimization, so the view does not compile on ASP.NET Core.
  - Remediation: Replace @Scripts.Render("~/bundles/jqueryval") with script tags for ~/js/jquery.validate.js and ~/js/jquery.validate.unobtrusive.js.
- **issue-60** [high] (system-web) Scripts.Render jqueryval bundle in Instructor Edit - `ContosoUniversity/Views/Instructor/Edit.cshtml` line 57
  - Description: The Scripts helper comes from System.Web.Optimization, so the view does not compile on ASP.NET Core.
  - Remediation: Replace @Scripts.Render("~/bundles/jqueryval") with script tags for ~/js/jquery.validate.js and ~/js/jquery.validate.unobtrusive.js.
- **issue-61** [high] (system-web) Scripts.Render jqueryval bundle in Students Create - `ContosoUniversity/Views/Students/Create.cshtml` line 55
  - Description: The Scripts helper comes from System.Web.Optimization, so the view does not compile on ASP.NET Core.
  - Remediation: Replace @Scripts.Render("~/bundles/jqueryval") with script tags for ~/js/jquery.validate.js and ~/js/jquery.validate.unobtrusive.js.
- **issue-62** [high] (system-web) Scripts.Render jqueryval bundle in Students Edit - `ContosoUniversity/Views/Students/Edit.cshtml` line 57
  - Description: The Scripts helper comes from System.Web.Optimization, so the view does not compile on ASP.NET Core.
  - Remediation: Replace @Scripts.Render("~/bundles/jqueryval") with script tags for ~/js/jquery.validate.js and ~/js/jquery.validate.unobtrusive.js.
- **issue-63** [high] (system-web) Styles.Render css bundle in _Layout - `ContosoUniversity/Views/Shared/_Layout.cshtml` line 7
  - Description: The Styles helper comes from System.Web.Optimization, so the layout does not compile on ASP.NET Core, which breaks every page.
  - Remediation: Replace @Styles.Render("~/Content/css") with link tags for ~/css/bootstrap.css and ~/css/site.css (files moved to wwwroot/css, same names).
- **issue-64** [high] (package-compatibility) PagedList.Mvc namespace in Students Index view - `ContosoUniversity/Views/Students/Index.cshtml` line 2
  - Description: PagedList.Mvc is System.Web.Mvc based and has no .NET 10 build, so the @using and model type do not compile.
  - Remediation: Change @model PagedList.IPagedList<...> and @using PagedList.Mvc to the X.PagedList and X.PagedList.Mvc.Core namespaces, and add _ViewImports.cshtml with @using X.PagedList.Mvc.Core.
- **issue-65** [high] (package-compatibility) Html.PagedListPager in Students Index view - `ContosoUniversity/Views/Students/Index.cshtml` line 62
  - Description: PagedListPager is an extension of System.Web.Mvc HtmlHelper from PagedList.Mvc, which does not exist on ASP.NET Core.
  - Remediation: Keep @Html.PagedListPager(Model, page => Url.Action(...)) with the X.PagedList.Mvc.Core namespace, keeping the page, sortOrder and currentFilter query names.
- **issue-66** [medium] (configuration) Views/Web.config Razor configuration - `ContosoUniversity/Views/Web.config` line 0
  - Description: The system.web.webPages.razor section, namespaces (System.Web.Mvc, System.Web.Optimization, System.Web.Routing) and BlockViewHandler are ignored by ASP.NET Core and the namespaces they imported are missing.
  - Remediation: Delete Views/Web.config (Razor host, namespaces and BlockViewHandler) and add Views/_ViewImports.cshtml with @using ContosoUniversity, @using ContosoUniversity.Models and @addTagHelper *, Microsoft.AspNetCore.Mvc.TagHelpers; views are not served directly in ASP.NET Core, so no handler is needed.
- **issue-67** [medium] (configuration) web.config appSettings are not read - `ContosoUniversity/Web.config` line 12
  - Description: ASP.NET Core does not read web.config appSettings, so the four settings have no effect.
  - Remediation: Drop the webpages:Version and webpages:Enabled settings, and carry ClientValidationEnabled and UnobtrusiveJavaScriptEnabled over by relying on the ASP.NET Core default (client validation on) or AddViewOptions(o => o.HtmlHelperOptions.ClientValidationEnabled = true) in Program.cs.
- **issue-68** [low] (configuration) web.config system.web compilation and httpRuntime - `ContosoUniversity/Web.config` line 19
  - Description: ASP.NET Core ignores system.web settings.
  - Remediation: Remove system.web compilation debug and httpRuntime targetFramework; use the Development environment and launchSettings.json instead.
- **issue-69** [medium] (system-web) httpModules ApplicationInsights module - `ContosoUniversity/Web.config` line 21
  - Description: HTTP modules are not run by ASP.NET Core and Microsoft.AI.Web does not exist on net10.0.
  - Remediation: Remove the httpModules entry for ApplicationInsightsHttpModule (lines 21-23) and register Application Insights with AddApplicationInsightsTelemetry() in Program.cs.
- **issue-70** [low] (configuration) assemblyBinding redirects - `ContosoUniversity/Web.config` line 25
  - Description: ASP.NET Core ignores binding redirects and most of the redirected assemblies no longer exist.
  - Remediation: Remove the runtime assemblyBinding redirects (Newtonsoft.Json, System.Web.*, WebGrease); .NET 10 resolves assemblies through the project's package versions.
- **issue-71** [medium] (configuration) system.webServer modules registration - `ContosoUniversity/Web.config` line 53
  - Description: The managed module registration refers to Microsoft.AI.Web, which does not exist on net10.0, and the IIS pipeline settings do not apply.
  - Remediation: Remove the system.webServer modules for ApplicationInsightsWebTracking and the validation element; if hosted on IIS keep only the ASP.NET Core Module web.config generated by publish.
- **issue-72** [low] (configuration) system.codedom compilers section - `ContosoUniversity/Web.config` line 60
  - Description: The DotNetCompilerPlatform providers are not used by ASP.NET Core and the package is dropped.
  - Remediation: Remove the system.codedom compilers section, which configures the legacy CodeDom C# and VB providers.
- **issue-73** [high] (configuration) EF6 entityFramework section with LocalDb default connection factory - `ContosoUniversity/Web.config` line 66
  - Description: EF 6.5 on .NET 10 does not read the entityFramework section of web.config, and there is no connectionStrings entry, so the LocalDbConnectionFactory (mssqllocaldb) setting is lost and the context would connect to a different default server and database name.
  - Remediation: Move the Entity Framework configuration from the web.config entityFramework section (and its configSections entry at line 9) into code: in SchoolConfiguration call SetDefaultConnectionFactory(new SqlConnectionFactory(connectionString)) or pass a named connection string from appsettings.json to SchoolContext, and keep the SqlClient provider through the System.Data.SqlClient package; the database server itself is separate work that the upgrade does not do.
- **issue-74** [low] (configuration) Web.Debug.config transform - `ContosoUniversity/Web.Debug.config` line 0
  - Description: web.config transforms are not applied to ASP.NET Core appsettings.
  - Remediation: Delete Web.Debug.config, a web.config transform; use appsettings.Development.json for debug settings.
- **issue-75** [low] (configuration) Web.Release.config transform - `ContosoUniversity/Web.Release.config` line 17
  - Description: web.config transforms are not applied to ASP.NET Core appsettings; the only transform removes compilation debug.
  - Remediation: Delete Web.Release.config, a web.config transform; use appsettings.Production.json for release settings.
- **issue-76** [medium] (configuration) ApplicationInsights.config for the Web SDK - `ContosoUniversity/ApplicationInsights.config` line 0
  - Description: The file lists telemetry initializers from Microsoft.AI.Web that do not exist on net10.0 and ASP.NET Core does not read it.
  - Remediation: Delete ApplicationInsights.config; its initializers and modules are System.Web based (Microsoft.AI.Web, WindowsServer); configure telemetry through AddApplicationInsightsTelemetry() and appsettings.json.
- **issue-77** [high] (mvc-migration) SchoolContext relies on web.config for its connection - `ContosoUniversity/DAL/SchoolContext.cs` line 7
  - Description: SchoolContext has no connection string and takes it from the EF convention and the web.config defaultConnectionFactory, which are not read on .NET 10.
  - Remediation: Add a constructor SchoolContext(string nameOrConnectionString) : base(nameOrConnectionString) (or a parameterless one that reads the connection string from IConfiguration) and register the context in Program.cs with the connection string from appsettings.json, keeping the same database name, and add Encrypt=False or TrustServerCertificate=True as the new SqlClient needs; creating or changing database objects is separate database work that the upgrade does not do.
- **issue-78** [medium] (package-compatibility) SchoolInterceptorLogging uses System.Data.SqlClient - `ContosoUniversity/DAL/SchoolInterceptorLogging.cs` line 6
  - Description: System.Data.SqlClient is not part of .NET 10, so the using does not compile without the package.
  - Remediation: Keep the interceptor and add the System.Data.SqlClient PackageReference so using System.Data.SqlClient compiles on .NET 10 (the namespace is not in the shared framework), and register it in Program.cs.
- **issue-79** [low] (package-compatibility) SchoolInterceptorTransientErrors reflects into SqlClient internals - `ContosoUniversity/DAL/SchoolInterceptorTransientErrors.cs` line 6
  - Description: The test-only interceptor builds SqlException through non-public constructors selected by parameter count, which throws InvalidOperationException on a SqlClient version whose constructors differ when the search text %Throw% is used.
  - Remediation: Add the System.Data.SqlClient PackageReference and re-check the reflection in CreateDummySqlException (private SqlError and SqlException constructors found by parameter count and Single()), or delete this test-only interceptor and its DbInterception.Add call.
- **issue-80** [medium] (mvc-migration) AssemblyInfo.cs duplicates SDK-generated attributes - `ContosoUniversity/Properties/AssemblyInfo.cs` line 7
  - Description: The SDK-style project generates AssemblyTitle, AssemblyVersion and the other attributes itself, so this file causes duplicate attribute errors (CS0579).
  - Remediation: Delete Properties/AssemblyInfo.cs or set <GenerateAssemblyInfo>false</GenerateAssemblyInfo> in the SDK-style project, and move the title, company and version values into project properties.
- **issue-81** [medium] (mvc-migration) Content folder is not served - `ContosoUniversity/Content/bootstrap.css` line 0
  - Description: ASP.NET Core serves static files only from wwwroot, so /Content/*.css returns 404.
  - Remediation: Move Content/bootstrap.css, bootstrap.min.css, Site.css and PagedList.css into wwwroot/css with the same names and update the link tags, and add app.UseStaticFiles() in Program.cs; only wwwroot is served.
- **issue-82** [medium] (mvc-migration) Scripts folder is not served - `ContosoUniversity/Scripts/jquery-1.10.2.js` line 0
  - Description: ASP.NET Core serves static files only from wwwroot, so /Scripts/*.js returns 404.
  - Remediation: Move the Scripts folder files (jquery-1.10.2, jquery.validate, jquery.validate.unobtrusive, bootstrap, modernizr, respond and the min files) into wwwroot/js with the same names; the intellisense and vsdoc files are not needed.
- **issue-83** [medium] (mvc-migration) fonts folder is not served - `ContosoUniversity/fonts/glyphicons-halflings-regular.woff` line 0
  - Description: ASP.NET Core serves static files only from wwwroot, so the glyphicon fonts return 404.
  - Remediation: Move the fonts folder (glyphicons-halflings-regular.eot, svg, ttf, woff) into wwwroot/fonts with the same names so the relative url(../fonts/...) in bootstrap.css still resolves.
- **issue-84** [low] (mvc-migration) favicon.ico is not served - `ContosoUniversity/favicon.ico` line 0
  - Description: ASP.NET Core serves static files only from wwwroot.
  - Remediation: Move favicon.ico into wwwroot so /favicon.ico is served.

## Dependencies
- Incompatible: none listed by the analysis (the System.Web based packages are issues 4-12).
- Upgradeable:
  - Newtonsoft.Json 6.0.4
  - bootstrap 3.0.0
  - jQuery 1.10.2
  - jQuery.Validation 1.11.1
  - Modernizr 2.6.2
  - Respond 1.2.0
- Build-tool analysis: old-style MSBuild project (ToolsVersion 15, packages.config) converted to an SDK-style project built with dotnet build.

## Transformation summary
- updatesCompleted: 12
- updatesFailed: 1
- filesModified: 80
- successRate: 92
- description: Converted the ASP.NET MVC 5 / .NET Framework 4.5.2 application to a single SDK-style ASP.NET Core MVC project on net10.0 (Program.cs, appsettings.json, wwwroot, Razor views, controllers, X.PagedList, Application Insights for ASP.NET Core) and kept Entity Framework 6 on 6.5.1; it builds with 0 errors and the project targets net10.0. There are no test projects (0 tests ran); the application started from a throwaway copy with no database and its non-data pages answered 200, but pages that read data were not exercised here.

## Changes made

### Convert the project file to an SDK-style net10.0 web project
- File: ContosoUniversity/ContosoUniversity.csproj (Line 1)
- Severity: Critical
- Category: mvc-migration
- Impact: The project now restores and builds with dotnet build on .NET 10; legacy imports, WebApplication targets, AssemblyInfo.cs and the packages-folder props are gone; migration .resx files keep their DependentUpon so the EF6 migration resources keep their names.
- Issues: issue-1, issue-2, issue-3, issue-80
- Original: `<TargetFrameworkVersion>v4.5.2</TargetFrameworkVersion> ... <OutputType>Library</OutputType>`
- Fixed: `<Project Sdk="Microsoft.NET.Sdk.Web"> ... <TargetFramework>net10.0</TargetFramework>`

### Remove System.Web based packages and references (MVC, Razor, WebPages, Optimization, Web.Infrastructure, WebGrease, Antlr, CodeDom, Net.Compilers)
- File: ContosoUniversity/ContosoUniversity.csproj (Line 10)
- Severity: Critical
- Category: package-compatibility
- Impact: Restore no longer needs any .NET Framework only package; ASP.NET Core MVC and Razor come from the shared framework of Microsoft.NET.Sdk.Web.
- Issues: issue-4, issue-5, issue-6, issue-7, issue-8, issue-9, issue-10, issue-11, issue-12
- Original: `<package id="Microsoft.AspNet.Mvc" version="5.2.3" /> <package id="Microsoft.AspNet.Web.Optimization" version="1.1.3" /> ... (packages.config)`
- Fixed: `<PackageReference Include="EntityFramework" Version="6.5.1" /> <PackageReference Include="X.PagedList" Version="10.6.0" />`

### EntityFramework 6.1.3 moved to 6.5.1 with System.Data.SqlClient
- File: ContosoUniversity/ContosoUniversity.csproj (Line 13)
- Severity: High
- Category: package-compatibility
- Impact: EF6 stays (code, context, migrations unchanged) and runs on .NET 10; System.Data.SqlClient is added so the interceptors and the EF6 SQL Server provider compile and load.
- Issues: issue-14, issue-78
- Original: `<package id="EntityFramework" version="6.1.3" targetFramework="net452" />`
- Fixed: `<PackageReference Include="EntityFramework" Version="6.5.1" /> <PackageReference Include="System.Data.SqlClient" Version="4.9.0" />`

### PagedList and PagedList.Mvc replaced by X.PagedList, X.PagedList.Extensions and X.PagedList.Mvc.Core
- File: ContosoUniversity/Controllers/StudentsController.cs (Line 12)
- Severity: High
- Category: package-compatibility
- Impact: Paging keeps ToPagedList(pageNumber, pageSize), the page/sortOrder/currentFilter query names and Html.PagedListPager in the Students index.
- Issues: issue-15, issue-16, issue-49, issue-64, issue-65
- Original: `using PagedList; ... @model PagedList.IPagedList<ContosoUniversity.Models.Student> @using PagedList.Mvc;`
- Fixed: `using X.PagedList; using X.PagedList.Extensions; ... @model X.PagedList.IPagedList<ContosoUniversity.Models.Student> @using X.PagedList.Mvc.Core;`

### Application Insights Web SDK replaced by Application Insights for ASP.NET Core
- File: ContosoUniversity/Program.cs (Line 15)
- Severity: High
- Category: package-compatibility
- Impact: The HTTP module, ApplicationInsights.config and Web SDK packages are gone. Like the old SDK without an instrumentation key, telemetry is switched on only when a connection string is configured, so the application starts without one.
- Issues: issue-13, issue-69, issue-71, issue-76
- Original: `<add name="ApplicationInsightsWebTracking" type="Microsoft.ApplicationInsights.Web.ApplicationInsightsHttpModule, Microsoft.AI.Web" />`
- Fixed: `builder.Services.AddApplicationInsightsTelemetry();`

### Global.asax, RouteConfig and FilterConfig moved into Program.cs
- File: ContosoUniversity/Program.cs (Line 12)
- Severity: Critical
- Category: mvc-migration
- Impact: Startup, the default route {controller=Home}/{action=Index}/{id?} (same URLs), the error handler (/Home/Error, with a new Error action), static files and the two EF6 command interceptors now start from Program.cs; the .axd ignore route and area registration are dropped (no areas, no .axd handlers on ASP.NET Core).
- Issues: issue-23, issue-24, issue-26, issue-27, issue-28
- Original: `public class MvcApplication : System.Web.HttpApplication { protected void Application_Start() { RouteConfig.RegisterRoutes(RouteTable.Routes); DbInterception.Add(new SchoolInterceptorTransientErrors()); ... } }`
- Fixed: `builder.Services.AddControllersWithViews(); DbInterception.Add(new SchoolInterceptorTransientErrors()); DbInterception.Add(new SchoolInterceptorLogging()); app.UseExceptionHandler("/Home/Error"); app.MapControllerRoute(name: "Default", pattern: "{controller=Home}/{action=Index}/{id?}");`

### Bundles replaced by script and link tags served from wwwroot
- File: ContosoUniversity/Views/Shared/_Layout.cshtml (Line 7)
- Severity: High
- Category: system-web
- Impact: BundleConfig and every Scripts.Render/Styles.Render call are replaced by plain tags for the same files in the same order (jquery.validate then jquery.validate.unobtrusive in the six form views).
- Issues: issue-25, issue-54, issue-55, issue-56, issue-57, issue-58, issue-59, issue-60, issue-61, issue-62, issue-63
- Original: `@Styles.Render("~/Content/css") @Scripts.Render("~/bundles/modernizr")`
- Fixed: `<link href="~/css/bootstrap.css" rel="stylesheet" /> <link href="~/css/Site.css" rel="stylesheet" /> <script src="~/js/modernizr-2.6.2.js"></script>`

### Controllers moved to Microsoft.AspNetCore.Mvc with constructor-injected SchoolContext
- File: ContosoUniversity/Controllers/CourseController.cs (Line 8)
- Severity: High
- Category: mvc-migration
- Impact: HttpStatusCodeResult/HttpNotFound became BadRequest()/NotFound(), Bind(Include=...) became Bind("...") with the same field lists, ActionResult became IActionResult, and the Dispose(bool) overrides were removed because the scoped SchoolContext is disposed by the container. Routes, action names and form field names are unchanged.
- Issues: issue-29, issue-30, issue-31, issue-32, issue-33, issue-34, issue-35, issue-37, issue-38, issue-39, issue-40, issue-41, issue-42, issue-43, issue-44, issue-45, issue-46, issue-47, issue-48, issue-50, issue-51, issue-52, issue-53
- Original: `public ActionResult Create([Bind(Include = "CourseID,Title,Credits,DepartmentID")] Course course) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);`
- Fixed: `public IActionResult Create([Bind("CourseID,Title,Credits,DepartmentID")] Course course) return BadRequest();`

### TryUpdateModel replaced by TryUpdateModelAsync
- File: ContosoUniversity/Controllers/StudentsController.cs (Line 148)
- Severity: High
- Category: mvc-migration
- Impact: Students edit keeps updating only LastName, FirstMidName and EnrollmentDate from the same posted fields.
- Issues: issue-36
- Original: `if (TryUpdateModel(studentToUpdate, "", new string[] { "LastName", "FirstMidName", "EnrollmentDate" }))`
- Fixed: `if (await TryUpdateModelAsync(studentToUpdate, "",     s => s.LastName, s => s.FirstMidName, s => s.EnrollmentDate))`

### web.config settings moved: EF connection string, Razor namespaces, removed web.config files
- File: ContosoUniversity/appsettings.json (Line 2)
- Severity: High
- Category: configuration
- Impact: The LocalDb default connection factory is replaced by the connection string SchoolContext (same LocalDB instance and database name that EF's convention produced, plus Encrypt=False for the SqlClient default) read in Program.cs and passed to SchoolContext; views get _ViewImports.cshtml instead of Views/Web.config; Web.config, Web.Debug.config, Web.Release.config, appSettings, system.web, binding redirects and codedom were removed (client validation is on by default in ASP.NET Core).
- Issues: issue-66, issue-67, issue-68, issue-70, issue-72, issue-73, issue-74, issue-75, issue-77
- Original: `<defaultConnectionFactory type="System.Data.Entity.Infrastructure.LocalDbConnectionFactory, EntityFramework"><parameters><parameter value="mssqllocaldb" /></parameters></defaultConnectionFactory> public class SchoolContext : DbContext`
- Fixed: `"SchoolContext": "Data Source=(localdb)\\mssqllocaldb;Initial Catalog=ContosoUniversity.DAL.SchoolContext;Integrated Security=True;MultipleActiveResultSets=True;Encrypt=False" public SchoolContext(string nameOrConnectionString) : base(nameOrConnectionString)`

### Content, Scripts, fonts and favicon moved to wwwroot
- File: ContosoUniversity/wwwroot/css/Site.css (Line 1)
- Severity: Medium
- Category: mvc-migration
- Impact: Static files are served by UseStaticFiles from wwwroot/css, wwwroot/js, wwwroot/fonts and wwwroot/favicon.ico at the same library versions (bootstrap 3.0.0, jQuery 1.10.2, jQuery.Validation 1.11.1, unobtrusive 3.2.3, Modernizr 2.6.2, Respond 1.2.0); bootstrap.css still finds ../fonts/. Design-time intellisense/vsdoc files were dropped.
- Issues: issue-17, issue-18, issue-19, issue-20, issue-21, issue-22, issue-81, issue-82, issue-83, issue-84
- Original: `Content/bootstrap.css, Scripts/jquery-1.10.2.js, fonts/glyphicons-halflings-regular.woff, favicon.ico`
- Fixed: `wwwroot/css/bootstrap.css, wwwroot/js/jquery-1.10.2.js, wwwroot/fonts/glyphicons-halflings-regular.woff, wwwroot/favicon.ico`

### SqlException test interceptor adapted to the System.Data.SqlClient 4.9 internal constructors
- File: ContosoUniversity/DAL/SchoolInterceptorTransientErrors.cs (Line 45)
- Severity: Low
- Category: package-compatibility
- Impact: The test-only %Throw% interceptor found its SqlError constructor by parameter count 7, which no longer exists (4.9.0 has 8 and 9 parameter constructors, checked by reflection), so it would throw InvalidOperationException; it now selects the 8-parameter constructor.
- Issues: issue-79
- Original: `.Where(c => c.GetParameters().Count() == 7).Single();`
- Fixed: `.Where(c => c.GetParameters().Count() == 8 && c.GetParameters()[7].ParameterType == typeof(Exception)).Single();`

## Changes not made

### Started with no database: ContosoUniversity started and answered its pages, data pages need the database
- File: ContosoUniversity/Program.cs (Line 1)
- Severity: Medium
- Category: runtime-verification
- Failure reason: There are no test projects in the solution, so 0 tests ran, 0 passed, 0 failed. The application was started from a throwaway copy with every connection string emptied (start-2.log ends 'start check: running'). With the emptied string every controller returned 500 ('The argument 'nameOrConnectionString' cannot be null, empty or contain only white space.'), which is the emptied setting and not a code fault; the static files /css/Site.css, /js/jquery-1.10.2.js, /favicon.ico and /fonts/glyphicons-halflings-regular.woff answered 200. A further run (start-3.log) in the copy used a connection string with no server (Initial Catalog only) to fetch only pages that do not query data: GET / 200 (2706 bytes), GET /Home/Contact 200 (2116 bytes), GET /Students/Create 200 (4260 bytes) and GET /Home/Error 200, with the layout's title, menu and stylesheet links in the output. It could not show any page that reads data (Home/About, Students, Course, Instructor lists, details, edit, delete, create with drop-downs), saving, paging, the EF6 interceptors, Application Insights telemetry (switched off without a connection string) or the LocalDB database itself, which is not available here (LocalDB is Windows only). The start ran on the .NET 10 SDK runtime installed here.
- Suggested approach: Run the application on a Windows host with SQL Server LocalDB or point ConnectionStrings:SchoolContext at the real SQL Server, then click through Students, Courses, Instructors and About.
- Issues: none

## Files changed
- Project file ContosoUniversity/ContosoUniversity.csproj converted; ContosoUniversity.sln project type updated.
- Added: ContosoUniversity/Program.cs, appsettings.json, appsettings.Development.json, Properties/launchSettings.json, Views/_ViewImports.cshtml, wwwroot/ (css, js, fonts, favicon.ico), M-UPGRADE.md.
- Modified: the four controllers, DAL/SchoolContext.cs, DAL/SchoolInterceptorTransientErrors.cs, DAL/SchoolInitializer.cs, ViewModels/InstructorIndexData.cs, Views/Shared/_Layout.cshtml, Views/Students/Index.cshtml and the six form views (Course, Instructor, Students Create/Edit).
- Deleted: Global.asax, Global.asax.cs, Web.config, Web.Debug.config, Web.Release.config, Views/Web.config, packages.config, ApplicationInsights.config, App_Start/ (BundleConfig, FilterConfig, RouteConfig), Properties/AssemblyInfo.cs, and the old Content/, Scripts/, fonts/ and favicon.ico (moved to wwwroot; intellisense and vsdoc scripts dropped).

## Build, tests and target
- compile_code: `dotnet build ContosoUniversity/ContosoUniversity.csproj` compiles with 0 errors (final run shows 6 CS0618 obsolete-type warnings for System.Data.SqlClient in the test interceptor, which is kept as it was); nothing was left out.
- Tests: the solution has no test project; 0 tests ran.
- Start check: see 'Changes not made' (started with no database, non-data pages answered 200).
- Target check: check_target answered that the project targets net10.0.
- Not compiled or tested here: pages and actions that read or write data, because the LocalDB/SQL Server database is not available here.

## After the upgrade
- Entity Framework 6 stays on 6.5.1 with System.Data.SqlClient 4.9.0; the connection string ConnectionStrings:SchoolContext in appsettings.json keeps the old LocalDB database name (ContosoUniversity.DAL.SchoolContext) and adds Encrypt=False because the SqlClient default is to encrypt; set the real server and keep or change Encrypt/TrustServerCertificate for your SQL Server certificate. LocalDB runs on Windows only. No database change or migration was made.
- API replacements made: System.Web.Mvc to Microsoft.AspNetCore.Mvc (IActionResult, BadRequest(), NotFound(), Bind("fields")), TryUpdateModel to TryUpdateModelAsync, Global.asax/RouteConfig/FilterConfig to Program.cs (MapControllerRoute, UseExceptionHandler('/Home/Error') outside Development, with a new Home/Error action), System.Web.Optimization bundles to plain script/link tags, HandleErrorAttribute to the exception handler middleware, ApplicationInsightsHttpModule to AddApplicationInsightsTelemetry, PagedList/PagedList.Mvc to X.PagedList 10.6.0 and X.PagedList.Mvc.Core 10.6.0 (the extension ToPagedList is in X.PagedList.Extensions).
- SchoolContext is now registered as a scoped service and injected into the controllers (the container disposes it); static files moved from Content/, Scripts/ and fonts/ to wwwroot/css, wwwroot/js and wwwroot/fonts, so bundle URLs such as /Content/css and /bundles/* no longer exist.
- Application Insights telemetry is registered only when ApplicationInsights:ConnectionString (or APPLICATIONINSIGHTS_CONNECTION_STRING) is set; set it to turn telemetry on.
- Not checked here: the new package versions were found in the local NuGet cache (EntityFramework 6.5.1, System.Data.SqlClient 4.9.0, X.PagedList 10.6.0, X.PagedList.Mvc.Core 10.6.0, Microsoft.ApplicationInsights.AspNetCore 3.2.0) and restored without NU1701 warnings; not checked against nuget.org. The layout still links to a /Department page that has no controller, as in the old application.
- No test project existed and none was added; add one (xUnit) for the controllers if wanted.
