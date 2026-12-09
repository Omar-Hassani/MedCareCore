using MedCareCore.Data;
using MedCareCore.IRepository;
using MedCareCore.Localization;
using MedCareCore.Repository;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.Extensions.Localization;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("MyConnection")));

// تسجيل الـ Unit of Work
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<MedCareCore.Services.INotificationService, MedCareCore.Services.NotificationService>();

// 🌐 دعم اللغتين (الإنجليزية والعربية) عبر ملفات ترجمة JSON داخل مجلد Resources
// يجب تسجيل الـ Factory الخاص بنا قبل AddLocalization حتى يُستخدم بدلاً من ملفات resx
builder.Services.AddSingleton<IStringLocalizerFactory, JsonStringLocalizerFactory>();
builder.Services.AddLocalization();
// إخراج الحروف العربية كما هي في HTML بدلاً من تحويلها إلى رموز &#x...; (صفحات أخف وأسهل للقراءة)
builder.Services.Configure<Microsoft.Extensions.WebEncoders.WebEncoderOptions>(o =>
    o.TextEncoderSettings = new System.Text.Encodings.Web.TextEncoderSettings(System.Text.Unicode.UnicodeRanges.All));

var supportedCultures = new[] { AppCultures.CreateEnglish(), AppCultures.CreateArabic() };
builder.Services.Configure<RequestLocalizationOptions>(options =>
{
    options.DefaultRequestCulture = new RequestCulture(supportedCultures[0]);
    options.SupportedCultures = supportedCultures;
    options.SupportedUICultures = supportedCultures;
    // اللغة تُحدد من زر التبديل (كوكي) أو من ?culture= فقط، وليس من لغة المتصفح
    options.RequestCultureProviders = new List<IRequestCultureProvider>
    {
        new QueryStringRequestCultureProvider(),
        new CookieRequestCultureProvider()
    };
});

// Add services to the container.
builder.Services.AddControllersWithViews(options =>
{
    // رسائل تحقق أوضح (ومترجمة) بدلاً من الرسائل الافتراضية
    string T(string s) => JsonStringLocalizer.Translate(s);
    var m = options.ModelBindingMessageProvider;
    m.SetValueMustNotBeNullAccessor(_ => T("This field is required."));
    m.SetMissingBindRequiredValueAccessor(_ => T("This field is required."));
    m.SetAttemptedValueIsInvalidAccessor((value, field) => string.IsNullOrEmpty(value)
        ? string.Format(T("Please select or enter a value for {0}."), T(field))
        : string.Format(T("'{0}' is not a valid value for {1}."), value, T(field)));
    m.SetValueIsInvalidAccessor(_ => T("Please enter a valid value."));
    m.SetValueMustBeANumberAccessor(field => string.Format(T("{0} must be a number."), T(field)));
})
.AddViewLocalization()
.AddDataAnnotationsLocalization(o =>
    o.DataAnnotationLocalizerProvider = (type, factory) => factory.Create(typeof(SharedResource)));

// 💡 إضافة خدمات الـ Identity وتفعيل الصلاحيات (Roles)
builder.Services.AddIdentity<IdentityUser, IdentityRole>(options => {
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 6; // إعدادات كلمة المرور سهلة للتجريب حالياً
})

.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders()
.AddErrorDescriber<LocalizedIdentityErrorDescriber>(); // رسائل أخطاء الحسابات مترجمة

// 💡 [تم الإضافة هنا بنجاح] تحديد مسار صفحة تسجيل الدخول المخصصة في حال حاول شخص غير مخول الدخول
builder.Services.ConfigureApplicationCookie(options => {
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
});


// تفعيل خدمات الـ Razor Pages لأن شاشات الـ Identity الافتراضية مبنية عليها
builder.Services.AddRazorPages();

builder.Services.AddScoped<MedCareCore.DbInitializer.DbInitializer>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRequestLocalization(); // تطبيق اللغة المختارة على كل طلب

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapRazorPages(); // 💡 لربط صفحات الـ Identity الافتراضية

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// كود تشغيل دالة الـ Seeding تلقائياً عند الإقلاع
using (var scope = app.Services.CreateScope())
{
    var dbInitializer = scope.ServiceProvider.GetRequiredService<MedCareCore.DbInitializer.DbInitializer>();
    dbInitializer.Initialize();
}

app.Run();

