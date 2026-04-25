using InstagramClone;
using InstagramClone.Hubs;
using InstagramClone.Mapping;
using InstagramClone.Services;
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddHttpContextAccessor();
builder.Services.AddMemoryCache();
builder.Services.AddAntiforgery(options => options.HeaderName = "RequestVerificationToken");


builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddScoped<IEmailSender, EmailSender>();
builder.Services.AddScoped<IPostInteractionService, PostInteractionService>();
builder.Services.AddScoped<IFollowService, FollowService>();
builder.Services.AddScoped<IStoryService, StoryService>();
builder.Services.AddScoped<IStoryValidator, StoryValidator>();
builder.Services.AddScoped<IBlockService, BlockService>();
builder.Services.AddScoped<IChatService, ChatService>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddSingleton<ChatConnectionManager>();
builder.Services.AddSignalR();
builder.Services.AddAutoMapper(opt => { opt.AddProfile<AccountProfile>(); opt.AddProfile<PostReportProfile>(); });
builder.Services.AddAuthentication().AddGoogle(googleOptions =>
{
    googleOptions.ClientId = builder.Configuration["Auth:Google:ClientID"]!;
    googleOptions.ClientSecret = builder.Configuration["Auth:Google:ClientSecret"]!;
});
Stripe.StripeConfiguration.ApiKey = builder.Configuration.GetSection("Stripe:SecretKey").Get<string>();
builder.Services.Configure<StripeSettings>(
    builder.Configuration.GetSection("Stripe"));
builder.Services.AddScoped<StripeService>();

builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.User.RequireUniqueEmail = true;
    options.SignIn.RequireConfirmedAccount = false;
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 6;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

builder.Services.AddScoped<IMediaService, MediaService>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    db.Database.Migrate();
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();
app.UseStatusCodePagesWithReExecute("/Error/NotFound");

app.UseAuthentication();
app.UseAuthorization();

app.MapHub<NotificationHub>("/notificationHub");
app.MapHub<ChatHub>("/chatHub");
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
