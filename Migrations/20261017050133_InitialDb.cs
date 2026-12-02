using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SmartClinic.Migrations
{
    /// <inheritdoc />
    public partial class InitialDb : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ContactMessages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Subject = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Message = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    IsRead = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContactMessages", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Roles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Roles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Services",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    IconOrImagePath = table.Column<string>(type: "nvarchar(260)", maxLength: 260, nullable: true),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Services", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Specialties",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IconOrImagePath = table.Column<string>(type: "nvarchar(260)", maxLength: 260, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Specialties", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Testimonials",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PatientName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Message = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    Rating = table.Column<int>(type: "int", nullable: false),
                    ImagePath = table.Column<string>(type: "nvarchar(260)", maxLength: 260, nullable: true),
                    IsVisible = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Testimonials", x => x.Id);
                    table.CheckConstraint("CK_Testimonials_Rating", "[Rating] BETWEEN 1 AND 5");
                });

            migrationBuilder.CreateTable(
                name: "WebsiteSettings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    ClinicName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    HeroTitle = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    HeroText = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    AboutText = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    Address = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    WorkingHours = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WebsiteSettings", x => x.Id);
                    table.CheckConstraint("CK_WebsiteSettings_SingleRow", "[Id] = 1");
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    RoleId = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Users_Roles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Roles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Doctors",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    SpecialtyId = table.Column<int>(type: "int", nullable: false),
                    Biography = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    YearsOfExperience = table.Column<int>(type: "int", nullable: false),
                    ConsultationInfo = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ImagePath = table.Column<string>(type: "nvarchar(260)", maxLength: 260, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Doctors", x => x.Id);
                    table.CheckConstraint("CK_Doctors_YearsOfExperience", "[YearsOfExperience] BETWEEN 0 AND 60");
                    table.ForeignKey(
                        name: "FK_Doctors_Specialties_SpecialtyId",
                        column: x => x.SpecialtyId,
                        principalTable: "Specialties",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Doctors_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Patients",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    DateOfBirth = table.Column<DateOnly>(type: "date", nullable: false),
                    Gender = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    ImagePath = table.Column<string>(type: "nvarchar(260)", maxLength: 260, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Patients", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Patients_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DoctorSchedules",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DoctorId = table.Column<int>(type: "int", nullable: false),
                    AvailableDate = table.Column<DateOnly>(type: "date", nullable: false),
                    StartTime = table.Column<TimeOnly>(type: "time(0)", nullable: false),
                    EndTime = table.Column<TimeOnly>(type: "time(0)", nullable: false),
                    SlotMinutes = table.Column<int>(type: "int", nullable: false),
                    IsAvailable = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DoctorSchedules", x => x.Id);
                    table.CheckConstraint("CK_DoctorSchedules_SlotMinutes", "[SlotMinutes] BETWEEN 5 AND 240");
                    table.CheckConstraint("CK_DoctorSchedules_TimeRange", "[EndTime] > [StartTime]");
                    table.ForeignKey(
                        name: "FK_DoctorSchedules_Doctors_DoctorId",
                        column: x => x.DoctorId,
                        principalTable: "Doctors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Appointments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PatientId = table.Column<int>(type: "int", nullable: false),
                    DoctorId = table.Column<int>(type: "int", nullable: false),
                    AppointmentDate = table.Column<DateOnly>(type: "date", nullable: false),
                    AppointmentTime = table.Column<TimeOnly>(type: "time(0)", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Appointments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Appointments_Doctors_DoctorId",
                        column: x => x.DoctorId,
                        principalTable: "Doctors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Appointments_Patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "Patients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "ContactMessages",
                columns: new[] { "Id", "CreatedAt", "Email", "FullName", "IsRead", "Message", "Subject" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 10, 16, 9, 30, 0, 0, DateTimeKind.Unspecified), "laith.omari@example.com", "Laith Omari", false, "Are you open during the public holidays this month?", "Working hours on holidays" },
                    { 2, new DateTime(2026, 10, 14, 14, 10, 0, 0, DateTimeKind.Unspecified), "hala.rashid@example.com", "Hala Rashid", false, "Which vaccinations can I book online for a 6-month-old?", "Pediatric vaccinations" },
                    { 3, new DateTime(2026, 10, 8, 11, 0, 0, 0, DateTimeKind.Unspecified), "adel.nimer@example.com", "Adel Nimer", true, "Just wanted to thank the team for the excellent care last week.", "Thank you" }
                });

            migrationBuilder.InsertData(
                table: "Roles",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Admin" },
                    { 2, "Doctor" },
                    { 3, "Patient" }
                });

            migrationBuilder.InsertData(
                table: "Services",
                columns: new[] { "Id", "Description", "DisplayOrder", "IconOrImagePath", "Title" },
                values: new object[,]
                {
                    { 1, "Talk to a general practitioner about symptoms, prescriptions and check-ups.", 1, "bi-stethoscope", "General Consultation" },
                    { 2, "Book directly with specialists in cardiology, dermatology, pediatrics and more.", 2, "bi-person-heart", "Specialist Care" },
                    { 3, "Choose a doctor, pick a free time slot and confirm in under a minute.", 3, "bi-calendar-check", "Online Booking" },
                    { 4, "Routine and travel vaccinations for children and adults.", 4, "bi-shield-plus", "Vaccinations" },
                    { 5, "Complete check-up packages with a clear follow-up plan.", 5, "bi-clipboard2-heart", "Health Check-ups" }
                });

            migrationBuilder.InsertData(
                table: "Specialties",
                columns: new[] { "Id", "Description", "IconOrImagePath", "IsActive", "Name" },
                values: new object[,]
                {
                    { 1, "Diagnosis and treatment of heart and blood-vessel conditions.", "bi-heart-pulse", true, "Cardiology" },
                    { 2, "Skin, hair and nail conditions, including allergies and acne.", "bi-bandaid", true, "Dermatology" },
                    { 3, "Medical care for infants, children and teenagers.", "bi-emoji-smile", true, "Pediatrics" },
                    { 4, "Bones, joints, muscles and sports injuries.", "bi-person-walking", true, "Orthopedics" },
                    { 5, "Disorders of the brain, spinal cord and nerves.", "bi-lightning", true, "Neurology" },
                    { 6, "First point of contact for everyday health problems and check-ups.", "bi-clipboard2-pulse", true, "General Medicine" },
                    { 7, "Oral health, dental treatment and cosmetic dentistry.", "bi-emoji-laughing", true, "Dentistry" },
                    { 8, "Eye examinations, vision correction and eye disease treatment.", "bi-eye", true, "Ophthalmology" }
                });

            migrationBuilder.InsertData(
                table: "Testimonials",
                columns: new[] { "Id", "CreatedAt", "ImagePath", "IsVisible", "Message", "PatientName", "Rating" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 3, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), null, true, "Booking was easy and the doctor was on time. I got my confirmation the same day.", "Rania M.", 5 },
                    { 2, new DateTime(2026, 4, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), null, true, "Clear explanations and a friendly team. I could see all my appointments in one place.", "Omar S.", 5 },
                    { 3, new DateTime(2026, 5, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), null, true, "Great care for my daughter. I would only ask for more evening slots.", "Dina K.", 4 },
                    { 4, new DateTime(2026, 6, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, "Good service overall, waiting time could be shorter.", "Yousef A.", 3 }
                });

            migrationBuilder.InsertData(
                table: "WebsiteSettings",
                columns: new[] { "Id", "AboutText", "Address", "ClinicName", "Email", "HeroText", "HeroTitle", "Phone", "WorkingHours" },
                values: new object[] { 1, "Smart Clinic brings experienced doctors from many specialties together in one place. Our online system lets patients book and manage appointments, and lets doctors focus on care instead of paperwork.", "12 Health Street, Amman", "Smart Clinic", "info@clinic.test", "Find the right doctor, see real availability and book your appointment online in a few clicks.", "Your health, scheduled the smart way", "0650000000", "Mon - Fri, 09:00 - 17:00" });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "CreatedAt", "Email", "FullName", "IsActive", "PasswordHash", "Phone", "RoleId" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "admin@clinic.test", "System Administrator", true, "AQAAAAEAAYagAAAAEK5H4eiYVlFJPwk0LPc5LscN5Jgy7TAwhtAR63viqvImfqIcwhIhndplak1CTQjnQg==", "0790000001", 1 },
                    { 2, new DateTime(2026, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "layla.haddad@clinic.test", "Dr. Layla Haddad", true, "AQAAAAEAAYagAAAAEJ70m9crGs6BYzG2TQuNyusudcloBOhGpXRghohOfrDL57VTTnTdaUXt0UyJPuBSyQ==", "0791000001", 2 },
                    { 3, new DateTime(2026, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "karim.nasser@clinic.test", "Dr. Karim Nasser", true, "AQAAAAEAAYagAAAAEJ70m9crGs6BYzG2TQuNyusudcloBOhGpXRghohOfrDL57VTTnTdaUXt0UyJPuBSyQ==", "0791000002", 2 },
                    { 4, new DateTime(2026, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "sara.mansour@clinic.test", "Dr. Sara Mansour", true, "AQAAAAEAAYagAAAAEJ70m9crGs6BYzG2TQuNyusudcloBOhGpXRghohOfrDL57VTTnTdaUXt0UyJPuBSyQ==", "0791000003", 2 },
                    { 5, new DateTime(2026, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "omar.khalil@clinic.test", "Dr. Omar Khalil", true, "AQAAAAEAAYagAAAAEJ70m9crGs6BYzG2TQuNyusudcloBOhGpXRghohOfrDL57VTTnTdaUXt0UyJPuBSyQ==", "0791000004", 2 },
                    { 6, new DateTime(2026, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "huda.salem@clinic.test", "Dr. Huda Salem", true, "AQAAAAEAAYagAAAAEJ70m9crGs6BYzG2TQuNyusudcloBOhGpXRghohOfrDL57VTTnTdaUXt0UyJPuBSyQ==", "0791000005", 2 },
                    { 7, new DateTime(2026, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "tariq.yousef@clinic.test", "Dr. Tariq Yousef", false, "AQAAAAEAAYagAAAAEJ70m9crGs6BYzG2TQuNyusudcloBOhGpXRghohOfrDL57VTTnTdaUXt0UyJPuBSyQ==", "0791000006", 2 },
                    { 8, new DateTime(2026, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "rania.mahmoud@clinic.test", "Rania Mahmoud", true, "AQAAAAEAAYagAAAAEPUnZwcnJR1CtDNa0jmB0tomCA80wyEq62vPhacM5qUZuNf53MAnnK6eWmrjzRs0Gw==", "0792000001", 3 },
                    { 9, new DateTime(2026, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "omar.said@clinic.test", "Omar Said", true, "AQAAAAEAAYagAAAAEPUnZwcnJR1CtDNa0jmB0tomCA80wyEq62vPhacM5qUZuNf53MAnnK6eWmrjzRs0Gw==", "0792000002", 3 },
                    { 10, new DateTime(2026, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "dina.khoury@clinic.test", "Dina Khoury", true, "AQAAAAEAAYagAAAAEPUnZwcnJR1CtDNa0jmB0tomCA80wyEq62vPhacM5qUZuNf53MAnnK6eWmrjzRs0Gw==", "0792000003", 3 },
                    { 11, new DateTime(2026, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "yousef.ali@clinic.test", "Yousef Ali", true, "AQAAAAEAAYagAAAAEPUnZwcnJR1CtDNa0jmB0tomCA80wyEq62vPhacM5qUZuNf53MAnnK6eWmrjzRs0Gw==", "0792000004", 3 },
                    { 12, new DateTime(2026, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "maya.fares@clinic.test", "Maya Fares", true, "AQAAAAEAAYagAAAAEPUnZwcnJR1CtDNa0jmB0tomCA80wyEq62vPhacM5qUZuNf53MAnnK6eWmrjzRs0Gw==", "0792000005", 3 },
                    { 13, new DateTime(2026, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "ziad.barakat@clinic.test", "Ziad Barakat", true, "AQAAAAEAAYagAAAAEPUnZwcnJR1CtDNa0jmB0tomCA80wyEq62vPhacM5qUZuNf53MAnnK6eWmrjzRs0Gw==", "0792000006", 3 },
                    { 14, new DateTime(2026, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "lina.hamdan@clinic.test", "Lina Hamdan", true, "AQAAAAEAAYagAAAAEPUnZwcnJR1CtDNa0jmB0tomCA80wyEq62vPhacM5qUZuNf53MAnnK6eWmrjzRs0Gw==", "0792000007", 3 },
                    { 15, new DateTime(2026, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "rami.jaber@clinic.test", "Rami Jaber", false, "AQAAAAEAAYagAAAAEPUnZwcnJR1CtDNa0jmB0tomCA80wyEq62vPhacM5qUZuNf53MAnnK6eWmrjzRs0Gw==", "0792000008", 3 }
                });

            migrationBuilder.InsertData(
                table: "Doctors",
                columns: new[] { "Id", "Biography", "ConsultationInfo", "ImagePath", "SpecialtyId", "UserId", "YearsOfExperience" },
                values: new object[,]
                {
                    { 1, "Consultant cardiologist focused on prevention, hypertension and heart-failure follow-up.", "First visit 40 minutes. Please bring previous ECG or lab reports.", null, 1, 2, 15 },
                    { 2, "Dermatologist treating acne, eczema, allergies and common skin infections.", "Avoid applying creams on the day of the visit.", null, 2, 3, 9 },
                    { 3, "Pediatrician with a special interest in child nutrition, growth and vaccination.", "Please bring the child's vaccination card.", null, 3, 4, 12 },
                    { 4, "Orthopedic surgeon for sports injuries, joint pain and fracture follow-up.", "Bring any X-ray or MRI images you already have.", null, 4, 5, 18 },
                    { 5, "General practitioner for everyday health problems, check-ups and chronic-disease care.", "Standard 20-minute consultation.", null, 6, 6, 7 },
                    { 6, "Dentist (currently on leave).", "Not accepting appointments at the moment.", null, 7, 7, 5 }
                });

            migrationBuilder.InsertData(
                table: "Patients",
                columns: new[] { "Id", "DateOfBirth", "Gender", "ImagePath", "UserId" },
                values: new object[,]
                {
                    { 1, new DateOnly(1991, 4, 12), "Female", null, 8 },
                    { 2, new DateOnly(1985, 9, 3), "Male", null, 9 },
                    { 3, new DateOnly(1998, 1, 25), "Female", null, 10 },
                    { 4, new DateOnly(1979, 11, 30), "Male", null, 11 },
                    { 5, new DateOnly(2001, 6, 8), "Female", null, 12 },
                    { 6, new DateOnly(1993, 2, 17), "Male", null, 13 },
                    { 7, new DateOnly(1988, 7, 21), "Female", null, 14 },
                    { 8, new DateOnly(1990, 5, 2), "Male", null, 15 }
                });

            migrationBuilder.InsertData(
                table: "Appointments",
                columns: new[] { "Id", "AppointmentDate", "AppointmentTime", "CreatedAt", "DoctorId", "Notes", "PatientId", "Status", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, new DateOnly(2026, 6, 8), new TimeOnly(9, 0, 0), new DateTime(2026, 6, 3, 9, 0, 0, 0, DateTimeKind.Unspecified), 1, null, 1, "Completed", null },
                    { 2, new DateOnly(2026, 6, 15), new TimeOnly(10, 0, 0), new DateTime(2026, 6, 10, 10, 0, 0, 0, DateTimeKind.Unspecified), 2, null, 2, "Completed", null },
                    { 3, new DateOnly(2026, 6, 24), new TimeOnly(11, 30, 0), new DateTime(2026, 6, 19, 11, 30, 0, 0, DateTimeKind.Unspecified), 3, null, 3, "Cancelled", null },
                    { 4, new DateOnly(2026, 7, 6), new TimeOnly(9, 30, 0), new DateTime(2026, 7, 1, 9, 30, 0, 0, DateTimeKind.Unspecified), 4, null, 4, "Completed", null },
                    { 5, new DateOnly(2026, 7, 14), new TimeOnly(10, 30, 0), new DateTime(2026, 7, 9, 10, 30, 0, 0, DateTimeKind.Unspecified), 1, null, 5, "Completed", null },
                    { 6, new DateOnly(2026, 7, 21), new TimeOnly(12, 0, 0), new DateTime(2026, 7, 16, 12, 0, 0, 0, DateTimeKind.Unspecified), 5, null, 1, "Completed", null },
                    { 7, new DateOnly(2026, 7, 28), new TimeOnly(9, 0, 0), new DateTime(2026, 7, 23, 9, 0, 0, 0, DateTimeKind.Unspecified), 2, null, 6, "Rejected", null },
                    { 8, new DateOnly(2026, 8, 4), new TimeOnly(10, 0, 0), new DateTime(2026, 7, 30, 10, 0, 0, 0, DateTimeKind.Unspecified), 3, null, 2, "Completed", null },
                    { 9, new DateOnly(2026, 8, 11), new TimeOnly(11, 0, 0), new DateTime(2026, 8, 6, 11, 0, 0, 0, DateTimeKind.Unspecified), 4, null, 7, "Completed", null },
                    { 10, new DateOnly(2026, 8, 13), new TimeOnly(9, 30, 0), new DateTime(2026, 8, 8, 9, 30, 0, 0, DateTimeKind.Unspecified), 1, null, 3, "Completed", null },
                    { 11, new DateOnly(2026, 8, 19), new TimeOnly(12, 30, 0), new DateTime(2026, 8, 14, 12, 30, 0, 0, DateTimeKind.Unspecified), 5, null, 4, "Cancelled", null },
                    { 12, new DateOnly(2026, 8, 26), new TimeOnly(10, 0, 0), new DateTime(2026, 8, 21, 10, 0, 0, 0, DateTimeKind.Unspecified), 2, null, 5, "Completed", null },
                    { 13, new DateOnly(2026, 9, 2), new TimeOnly(9, 0, 0), new DateTime(2026, 8, 28, 9, 0, 0, 0, DateTimeKind.Unspecified), 3, null, 6, "Completed", null },
                    { 14, new DateOnly(2026, 9, 8), new TimeOnly(10, 30, 0), new DateTime(2026, 9, 3, 10, 30, 0, 0, DateTimeKind.Unspecified), 4, null, 1, "Completed", null },
                    { 15, new DateOnly(2026, 9, 10), new TimeOnly(11, 0, 0), new DateTime(2026, 9, 5, 11, 0, 0, 0, DateTimeKind.Unspecified), 1, null, 7, "Completed", null },
                    { 16, new DateOnly(2026, 9, 15), new TimeOnly(9, 30, 0), new DateTime(2026, 9, 10, 9, 30, 0, 0, DateTimeKind.Unspecified), 5, null, 2, "Completed", null },
                    { 17, new DateOnly(2026, 9, 22), new TimeOnly(12, 0, 0), new DateTime(2026, 9, 17, 12, 0, 0, 0, DateTimeKind.Unspecified), 2, null, 3, "Rejected", null },
                    { 18, new DateOnly(2026, 9, 29), new TimeOnly(10, 0, 0), new DateTime(2026, 9, 24, 10, 0, 0, 0, DateTimeKind.Unspecified), 3, null, 4, "Completed", null },
                    { 19, new DateOnly(2026, 10, 1), new TimeOnly(9, 0, 0), new DateTime(2026, 9, 26, 9, 0, 0, 0, DateTimeKind.Unspecified), 4, null, 5, "Completed", null },
                    { 20, new DateOnly(2026, 10, 6), new TimeOnly(10, 30, 0), new DateTime(2026, 10, 1, 10, 30, 0, 0, DateTimeKind.Unspecified), 1, null, 6, "Completed", null },
                    { 21, new DateOnly(2026, 10, 8), new TimeOnly(11, 30, 0), new DateTime(2026, 10, 3, 11, 30, 0, 0, DateTimeKind.Unspecified), 2, null, 1, "Completed", null },
                    { 22, new DateOnly(2026, 10, 13), new TimeOnly(9, 30, 0), new DateTime(2026, 10, 8, 9, 30, 0, 0, DateTimeKind.Unspecified), 5, null, 7, "Cancelled", null },
                    { 23, new DateOnly(2026, 10, 15), new TimeOnly(10, 0, 0), new DateTime(2026, 10, 10, 10, 0, 0, 0, DateTimeKind.Unspecified), 3, null, 2, "Completed", null },
                    { 24, new DateOnly(2026, 10, 19), new TimeOnly(9, 0, 0), new DateTime(2026, 10, 14, 9, 0, 0, 0, DateTimeKind.Unspecified), 1, null, 3, "Accepted", null },
                    { 25, new DateOnly(2026, 10, 19), new TimeOnly(10, 0, 0), new DateTime(2026, 10, 14, 10, 0, 0, 0, DateTimeKind.Unspecified), 2, null, 4, "Pending", null },
                    { 26, new DateOnly(2026, 10, 20), new TimeOnly(9, 30, 0), new DateTime(2026, 10, 15, 9, 30, 0, 0, DateTimeKind.Unspecified), 3, null, 5, "Accepted", null },
                    { 27, new DateOnly(2026, 10, 21), new TimeOnly(11, 0, 0), new DateTime(2026, 10, 16, 10, 0, 0, 0, DateTimeKind.Unspecified), 4, null, 6, "Pending", null },
                    { 28, new DateOnly(2026, 10, 22), new TimeOnly(12, 0, 0), new DateTime(2026, 10, 16, 10, 0, 0, 0, DateTimeKind.Unspecified), 5, null, 1, "Accepted", null },
                    { 29, new DateOnly(2026, 10, 26), new TimeOnly(10, 30, 0), new DateTime(2026, 10, 16, 10, 0, 0, 0, DateTimeKind.Unspecified), 1, null, 7, "Pending", null },
                    { 30, new DateOnly(2026, 10, 27), new TimeOnly(9, 0, 0), new DateTime(2026, 10, 16, 10, 0, 0, 0, DateTimeKind.Unspecified), 2, null, 2, "Pending", null },
                    { 31, new DateOnly(2026, 10, 28), new TimeOnly(10, 0, 0), new DateTime(2026, 10, 16, 10, 0, 0, 0, DateTimeKind.Unspecified), 4, null, 3, "Accepted", null },
                    { 32, new DateOnly(2026, 11, 2), new TimeOnly(11, 30, 0), new DateTime(2026, 10, 16, 10, 0, 0, 0, DateTimeKind.Unspecified), 5, null, 4, "Cancelled", null },
                    { 33, new DateOnly(2026, 11, 4), new TimeOnly(9, 30, 0), new DateTime(2026, 10, 16, 10, 0, 0, 0, DateTimeKind.Unspecified), 1, null, 5, "Pending", null }
                });

            migrationBuilder.InsertData(
                table: "DoctorSchedules",
                columns: new[] { "Id", "AvailableDate", "DoctorId", "EndTime", "IsAvailable", "SlotMinutes", "StartTime" },
                values: new object[,]
                {
                    { 1, new DateOnly(2026, 10, 19), 1, new TimeOnly(13, 0, 0), true, 30, new TimeOnly(9, 0, 0) },
                    { 2, new DateOnly(2026, 10, 20), 1, new TimeOnly(13, 0, 0), true, 30, new TimeOnly(9, 0, 0) },
                    { 3, new DateOnly(2026, 10, 21), 1, new TimeOnly(13, 0, 0), true, 30, new TimeOnly(9, 0, 0) },
                    { 4, new DateOnly(2026, 10, 22), 1, new TimeOnly(13, 0, 0), true, 30, new TimeOnly(9, 0, 0) },
                    { 5, new DateOnly(2026, 10, 23), 1, new TimeOnly(13, 0, 0), true, 30, new TimeOnly(9, 0, 0) },
                    { 6, new DateOnly(2026, 10, 26), 1, new TimeOnly(13, 0, 0), true, 30, new TimeOnly(9, 0, 0) },
                    { 7, new DateOnly(2026, 10, 27), 1, new TimeOnly(13, 0, 0), true, 30, new TimeOnly(9, 0, 0) },
                    { 8, new DateOnly(2026, 10, 28), 1, new TimeOnly(13, 0, 0), true, 30, new TimeOnly(9, 0, 0) },
                    { 9, new DateOnly(2026, 10, 29), 1, new TimeOnly(13, 0, 0), true, 30, new TimeOnly(9, 0, 0) },
                    { 10, new DateOnly(2026, 10, 30), 1, new TimeOnly(13, 0, 0), true, 30, new TimeOnly(9, 0, 0) },
                    { 11, new DateOnly(2026, 11, 2), 1, new TimeOnly(13, 0, 0), true, 30, new TimeOnly(9, 0, 0) },
                    { 12, new DateOnly(2026, 11, 3), 1, new TimeOnly(13, 0, 0), true, 30, new TimeOnly(9, 0, 0) },
                    { 13, new DateOnly(2026, 11, 4), 1, new TimeOnly(13, 0, 0), true, 30, new TimeOnly(9, 0, 0) },
                    { 14, new DateOnly(2026, 11, 5), 1, new TimeOnly(13, 0, 0), true, 30, new TimeOnly(9, 0, 0) },
                    { 15, new DateOnly(2026, 11, 6), 1, new TimeOnly(13, 0, 0), true, 30, new TimeOnly(9, 0, 0) },
                    { 16, new DateOnly(2026, 11, 9), 1, new TimeOnly(13, 0, 0), true, 30, new TimeOnly(9, 0, 0) },
                    { 17, new DateOnly(2026, 11, 10), 1, new TimeOnly(13, 0, 0), true, 30, new TimeOnly(9, 0, 0) },
                    { 18, new DateOnly(2026, 11, 11), 1, new TimeOnly(13, 0, 0), true, 30, new TimeOnly(9, 0, 0) },
                    { 19, new DateOnly(2026, 11, 12), 1, new TimeOnly(13, 0, 0), true, 30, new TimeOnly(9, 0, 0) },
                    { 20, new DateOnly(2026, 11, 13), 1, new TimeOnly(13, 0, 0), true, 30, new TimeOnly(9, 0, 0) },
                    { 21, new DateOnly(2026, 10, 19), 2, new TimeOnly(13, 0, 0), true, 30, new TimeOnly(9, 0, 0) },
                    { 22, new DateOnly(2026, 10, 20), 2, new TimeOnly(13, 0, 0), true, 30, new TimeOnly(9, 0, 0) },
                    { 23, new DateOnly(2026, 10, 21), 2, new TimeOnly(13, 0, 0), true, 30, new TimeOnly(9, 0, 0) },
                    { 24, new DateOnly(2026, 10, 22), 2, new TimeOnly(13, 0, 0), true, 30, new TimeOnly(9, 0, 0) },
                    { 25, new DateOnly(2026, 10, 23), 2, new TimeOnly(13, 0, 0), true, 30, new TimeOnly(9, 0, 0) },
                    { 26, new DateOnly(2026, 10, 26), 2, new TimeOnly(13, 0, 0), true, 30, new TimeOnly(9, 0, 0) },
                    { 27, new DateOnly(2026, 10, 27), 2, new TimeOnly(13, 0, 0), true, 30, new TimeOnly(9, 0, 0) },
                    { 28, new DateOnly(2026, 10, 28), 2, new TimeOnly(13, 0, 0), true, 30, new TimeOnly(9, 0, 0) },
                    { 29, new DateOnly(2026, 10, 29), 2, new TimeOnly(13, 0, 0), true, 30, new TimeOnly(9, 0, 0) },
                    { 30, new DateOnly(2026, 10, 30), 2, new TimeOnly(13, 0, 0), true, 30, new TimeOnly(9, 0, 0) },
                    { 31, new DateOnly(2026, 11, 2), 2, new TimeOnly(13, 0, 0), true, 30, new TimeOnly(9, 0, 0) },
                    { 32, new DateOnly(2026, 11, 3), 2, new TimeOnly(13, 0, 0), true, 30, new TimeOnly(9, 0, 0) },
                    { 33, new DateOnly(2026, 11, 4), 2, new TimeOnly(13, 0, 0), true, 30, new TimeOnly(9, 0, 0) },
                    { 34, new DateOnly(2026, 11, 5), 2, new TimeOnly(13, 0, 0), true, 30, new TimeOnly(9, 0, 0) },
                    { 35, new DateOnly(2026, 11, 6), 2, new TimeOnly(13, 0, 0), true, 30, new TimeOnly(9, 0, 0) },
                    { 36, new DateOnly(2026, 11, 9), 2, new TimeOnly(13, 0, 0), true, 30, new TimeOnly(9, 0, 0) },
                    { 37, new DateOnly(2026, 11, 10), 2, new TimeOnly(13, 0, 0), true, 30, new TimeOnly(9, 0, 0) },
                    { 38, new DateOnly(2026, 11, 11), 2, new TimeOnly(13, 0, 0), true, 30, new TimeOnly(9, 0, 0) },
                    { 39, new DateOnly(2026, 11, 12), 2, new TimeOnly(13, 0, 0), true, 30, new TimeOnly(9, 0, 0) },
                    { 40, new DateOnly(2026, 11, 13), 2, new TimeOnly(13, 0, 0), true, 30, new TimeOnly(9, 0, 0) },
                    { 41, new DateOnly(2026, 10, 19), 3, new TimeOnly(13, 0, 0), true, 30, new TimeOnly(9, 0, 0) },
                    { 42, new DateOnly(2026, 10, 20), 3, new TimeOnly(13, 0, 0), true, 30, new TimeOnly(9, 0, 0) },
                    { 43, new DateOnly(2026, 10, 21), 3, new TimeOnly(13, 0, 0), true, 30, new TimeOnly(9, 0, 0) },
                    { 44, new DateOnly(2026, 10, 22), 3, new TimeOnly(13, 0, 0), true, 30, new TimeOnly(9, 0, 0) },
                    { 45, new DateOnly(2026, 10, 23), 3, new TimeOnly(13, 0, 0), true, 30, new TimeOnly(9, 0, 0) },
                    { 46, new DateOnly(2026, 10, 26), 3, new TimeOnly(13, 0, 0), true, 30, new TimeOnly(9, 0, 0) },
                    { 47, new DateOnly(2026, 10, 27), 3, new TimeOnly(13, 0, 0), true, 30, new TimeOnly(9, 0, 0) },
                    { 48, new DateOnly(2026, 10, 28), 3, new TimeOnly(13, 0, 0), true, 30, new TimeOnly(9, 0, 0) },
                    { 49, new DateOnly(2026, 10, 29), 3, new TimeOnly(13, 0, 0), true, 30, new TimeOnly(9, 0, 0) },
                    { 50, new DateOnly(2026, 10, 30), 3, new TimeOnly(13, 0, 0), true, 30, new TimeOnly(9, 0, 0) },
                    { 51, new DateOnly(2026, 11, 2), 3, new TimeOnly(13, 0, 0), true, 30, new TimeOnly(9, 0, 0) },
                    { 52, new DateOnly(2026, 11, 3), 3, new TimeOnly(13, 0, 0), true, 30, new TimeOnly(9, 0, 0) },
                    { 53, new DateOnly(2026, 11, 4), 3, new TimeOnly(13, 0, 0), true, 30, new TimeOnly(9, 0, 0) },
                    { 54, new DateOnly(2026, 11, 5), 3, new TimeOnly(13, 0, 0), true, 30, new TimeOnly(9, 0, 0) },
                    { 55, new DateOnly(2026, 11, 6), 3, new TimeOnly(13, 0, 0), true, 30, new TimeOnly(9, 0, 0) },
                    { 56, new DateOnly(2026, 11, 9), 3, new TimeOnly(13, 0, 0), true, 30, new TimeOnly(9, 0, 0) },
                    { 57, new DateOnly(2026, 11, 10), 3, new TimeOnly(13, 0, 0), true, 30, new TimeOnly(9, 0, 0) },
                    { 58, new DateOnly(2026, 11, 11), 3, new TimeOnly(13, 0, 0), true, 30, new TimeOnly(9, 0, 0) },
                    { 59, new DateOnly(2026, 11, 12), 3, new TimeOnly(13, 0, 0), true, 30, new TimeOnly(9, 0, 0) },
                    { 60, new DateOnly(2026, 11, 13), 3, new TimeOnly(13, 0, 0), true, 30, new TimeOnly(9, 0, 0) },
                    { 61, new DateOnly(2026, 10, 19), 4, new TimeOnly(13, 0, 0), true, 30, new TimeOnly(9, 0, 0) },
                    { 62, new DateOnly(2026, 10, 20), 4, new TimeOnly(13, 0, 0), true, 30, new TimeOnly(9, 0, 0) },
                    { 63, new DateOnly(2026, 10, 21), 4, new TimeOnly(13, 0, 0), true, 30, new TimeOnly(9, 0, 0) },
                    { 64, new DateOnly(2026, 10, 22), 4, new TimeOnly(13, 0, 0), true, 30, new TimeOnly(9, 0, 0) },
                    { 65, new DateOnly(2026, 10, 23), 4, new TimeOnly(13, 0, 0), true, 30, new TimeOnly(9, 0, 0) },
                    { 66, new DateOnly(2026, 10, 26), 4, new TimeOnly(13, 0, 0), true, 30, new TimeOnly(9, 0, 0) },
                    { 67, new DateOnly(2026, 10, 27), 4, new TimeOnly(13, 0, 0), true, 30, new TimeOnly(9, 0, 0) },
                    { 68, new DateOnly(2026, 10, 28), 4, new TimeOnly(13, 0, 0), true, 30, new TimeOnly(9, 0, 0) },
                    { 69, new DateOnly(2026, 10, 29), 4, new TimeOnly(13, 0, 0), true, 30, new TimeOnly(9, 0, 0) },
                    { 70, new DateOnly(2026, 10, 30), 4, new TimeOnly(13, 0, 0), true, 30, new TimeOnly(9, 0, 0) },
                    { 71, new DateOnly(2026, 11, 2), 4, new TimeOnly(13, 0, 0), true, 30, new TimeOnly(9, 0, 0) },
                    { 72, new DateOnly(2026, 11, 3), 4, new TimeOnly(13, 0, 0), true, 30, new TimeOnly(9, 0, 0) },
                    { 73, new DateOnly(2026, 11, 4), 4, new TimeOnly(13, 0, 0), true, 30, new TimeOnly(9, 0, 0) },
                    { 74, new DateOnly(2026, 11, 5), 4, new TimeOnly(13, 0, 0), true, 30, new TimeOnly(9, 0, 0) },
                    { 75, new DateOnly(2026, 11, 6), 4, new TimeOnly(13, 0, 0), true, 30, new TimeOnly(9, 0, 0) },
                    { 76, new DateOnly(2026, 11, 9), 4, new TimeOnly(13, 0, 0), true, 30, new TimeOnly(9, 0, 0) },
                    { 77, new DateOnly(2026, 11, 10), 4, new TimeOnly(13, 0, 0), true, 30, new TimeOnly(9, 0, 0) },
                    { 78, new DateOnly(2026, 11, 11), 4, new TimeOnly(13, 0, 0), true, 30, new TimeOnly(9, 0, 0) },
                    { 79, new DateOnly(2026, 11, 12), 4, new TimeOnly(13, 0, 0), true, 30, new TimeOnly(9, 0, 0) },
                    { 80, new DateOnly(2026, 11, 13), 4, new TimeOnly(13, 0, 0), true, 30, new TimeOnly(9, 0, 0) },
                    { 81, new DateOnly(2026, 10, 19), 5, new TimeOnly(13, 0, 0), true, 30, new TimeOnly(9, 0, 0) },
                    { 82, new DateOnly(2026, 10, 20), 5, new TimeOnly(13, 0, 0), true, 30, new TimeOnly(9, 0, 0) },
                    { 83, new DateOnly(2026, 10, 21), 5, new TimeOnly(13, 0, 0), true, 30, new TimeOnly(9, 0, 0) },
                    { 84, new DateOnly(2026, 10, 22), 5, new TimeOnly(13, 0, 0), true, 30, new TimeOnly(9, 0, 0) },
                    { 85, new DateOnly(2026, 10, 23), 5, new TimeOnly(13, 0, 0), true, 30, new TimeOnly(9, 0, 0) },
                    { 86, new DateOnly(2026, 10, 26), 5, new TimeOnly(13, 0, 0), true, 30, new TimeOnly(9, 0, 0) },
                    { 87, new DateOnly(2026, 10, 27), 5, new TimeOnly(13, 0, 0), true, 30, new TimeOnly(9, 0, 0) },
                    { 88, new DateOnly(2026, 10, 28), 5, new TimeOnly(13, 0, 0), true, 30, new TimeOnly(9, 0, 0) },
                    { 89, new DateOnly(2026, 10, 29), 5, new TimeOnly(13, 0, 0), true, 30, new TimeOnly(9, 0, 0) },
                    { 90, new DateOnly(2026, 10, 30), 5, new TimeOnly(13, 0, 0), true, 30, new TimeOnly(9, 0, 0) },
                    { 91, new DateOnly(2026, 11, 2), 5, new TimeOnly(13, 0, 0), true, 30, new TimeOnly(9, 0, 0) },
                    { 92, new DateOnly(2026, 11, 3), 5, new TimeOnly(13, 0, 0), true, 30, new TimeOnly(9, 0, 0) },
                    { 93, new DateOnly(2026, 11, 4), 5, new TimeOnly(13, 0, 0), true, 30, new TimeOnly(9, 0, 0) },
                    { 94, new DateOnly(2026, 11, 5), 5, new TimeOnly(13, 0, 0), true, 30, new TimeOnly(9, 0, 0) },
                    { 95, new DateOnly(2026, 11, 6), 5, new TimeOnly(13, 0, 0), true, 30, new TimeOnly(9, 0, 0) },
                    { 96, new DateOnly(2026, 11, 9), 5, new TimeOnly(13, 0, 0), true, 30, new TimeOnly(9, 0, 0) },
                    { 97, new DateOnly(2026, 11, 10), 5, new TimeOnly(13, 0, 0), true, 30, new TimeOnly(9, 0, 0) },
                    { 98, new DateOnly(2026, 11, 11), 5, new TimeOnly(13, 0, 0), true, 30, new TimeOnly(9, 0, 0) },
                    { 99, new DateOnly(2026, 11, 12), 5, new TimeOnly(13, 0, 0), true, 30, new TimeOnly(9, 0, 0) },
                    { 100, new DateOnly(2026, 11, 13), 5, new TimeOnly(13, 0, 0), true, 30, new TimeOnly(9, 0, 0) }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Appointments_AppointmentDate",
                table: "Appointments",
                column: "AppointmentDate");

            migrationBuilder.CreateIndex(
                name: "IX_Appointments_PatientId_AppointmentDate",
                table: "Appointments",
                columns: new[] { "PatientId", "AppointmentDate" });

            migrationBuilder.CreateIndex(
                name: "IX_Appointments_Status",
                table: "Appointments",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "UX_Appointments_ActiveSlot",
                table: "Appointments",
                columns: new[] { "DoctorId", "AppointmentDate", "AppointmentTime" },
                unique: true,
                filter: "[Status] IN ('Pending','Accepted','Completed')");

            migrationBuilder.CreateIndex(
                name: "IX_ContactMessages_IsRead",
                table: "ContactMessages",
                column: "IsRead");

            migrationBuilder.CreateIndex(
                name: "IX_Doctors_SpecialtyId",
                table: "Doctors",
                column: "SpecialtyId");

            migrationBuilder.CreateIndex(
                name: "IX_Doctors_UserId",
                table: "Doctors",
                column: "UserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DoctorSchedules_DoctorId_AvailableDate",
                table: "DoctorSchedules",
                columns: new[] { "DoctorId", "AvailableDate" });

            migrationBuilder.CreateIndex(
                name: "IX_Patients_UserId",
                table: "Patients",
                column: "UserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Roles_Name",
                table: "Roles",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Specialties_Name",
                table: "Specialties",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                table: "Users",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_RoleId",
                table: "Users",
                column: "RoleId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Appointments");

            migrationBuilder.DropTable(
                name: "ContactMessages");

            migrationBuilder.DropTable(
                name: "DoctorSchedules");

            migrationBuilder.DropTable(
                name: "Services");

            migrationBuilder.DropTable(
                name: "Testimonials");

            migrationBuilder.DropTable(
                name: "WebsiteSettings");

            migrationBuilder.DropTable(
                name: "Patients");

            migrationBuilder.DropTable(
                name: "Doctors");

            migrationBuilder.DropTable(
                name: "Specialties");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Roles");
        }
    }
}
