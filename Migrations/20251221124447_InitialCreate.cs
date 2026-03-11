using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace TrainBooking.Api.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "coaches",
                columns: table => new
                {
                    CoachNo = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    Manufacturer = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    LastMaintained = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Mileage = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_coaches", x => x.CoachNo);
                });

            migrationBuilder.CreateTable(
                name: "seats",
                columns: table => new
                {
                    SeatNo = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Type = table.Column<int>(type: "integer", maxLength: 10, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_seats", x => x.SeatNo);
                });

            migrationBuilder.CreateTable(
                name: "stations",
                columns: table => new
                {
                    StationCode = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    StationName = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    NoOfPlatform = table.Column<int>(type: "integer", nullable: true),
                    State = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_stations", x => x.StationCode);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Dob = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Email = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Gender = table.Column<string>(type: "text", nullable: false),
                    UserType = table.Column<string>(type: "text", nullable: false),
                    ContactNo = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    ResidenceCity = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    Comm = table.Column<decimal>(type: "numeric", nullable: true),
                    DateJoined = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    PasswordHash = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.UserId);
                });

            migrationBuilder.CreateTable(
                name: "trainroutes",
                columns: table => new
                {
                    TrainRouteNo = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    TrainRouteName = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    StartStationCode = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    EndStationCode = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    TotalDistKm = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_trainroutes", x => x.TrainRouteNo);
                    table.ForeignKey(
                        name: "FK_trainroutes_stations_EndStationCode",
                        column: x => x.EndStationCode,
                        principalTable: "stations",
                        principalColumn: "StationCode",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_trainroutes_stations_StartStationCode",
                        column: x => x.StartStationCode,
                        principalTable: "stations",
                        principalColumn: "StationCode",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "passengers",
                columns: table => new
                {
                    AadharNo = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                    Name = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Age = table.Column<int>(type: "integer", nullable: false),
                    Gender = table.Column<string>(type: "text", nullable: false),
                    PassengerType = table.Column<string>(type: "text", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_passengers", x => x.AadharNo);
                    table.ForeignKey(
                        name: "FK_passengers_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "trains",
                columns: table => new
                {
                    TrainNo = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    TrainName = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    RouteNo = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    JourneyTime = table.Column<TimeSpan>(type: "interval", nullable: false),
                    Type = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_trains", x => x.TrainNo);
                    table.ForeignKey(
                        name: "FK_trains_trainroutes_RouteNo",
                        column: x => x.RouteNo,
                        principalTable: "trainroutes",
                        principalColumn: "TrainRouteNo",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "act_coaches",
                columns: table => new
                {
                    TrainNo = table.Column<int>(type: "integer", nullable: false),
                    CoachNo = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    DateFrom = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_act_coaches", x => new { x.TrainNo, x.CoachNo, x.DateFrom });
                    table.ForeignKey(
                        name: "FK_act_coaches_coaches_CoachNo",
                        column: x => x.CoachNo,
                        principalTable: "coaches",
                        principalColumn: "CoachNo",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_act_coaches_trains_TrainNo",
                        column: x => x.TrainNo,
                        principalTable: "trains",
                        principalColumn: "TrainNo",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tickets",
                columns: table => new
                {
                    TicketId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Status = table.Column<string>(type: "text", nullable: false),
                    DateOfJourney = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Fare = table.Column<double>(type: "double precision", nullable: false),
                    Discount = table.Column<decimal>(type: "numeric", nullable: true),
                    AgentCommission = table.Column<decimal>(type: "numeric", nullable: true),
                    BookingDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    TotalAmount = table.Column<decimal>(type: "numeric", nullable: false),
                    FromStationCode = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    ToStationCode = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    TrainNo = table.Column<int>(type: "integer", nullable: false),
                    CoachNo = table.Column<string>(type: "character varying(10)", nullable: false),
                    SeatNo = table.Column<int>(type: "integer", nullable: false),
                    PassengerId = table.Column<string>(type: "character varying(16)", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tickets", x => x.TicketId);
                    table.ForeignKey(
                        name: "FK_tickets_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tickets_coaches_CoachNo",
                        column: x => x.CoachNo,
                        principalTable: "coaches",
                        principalColumn: "CoachNo",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tickets_passengers_PassengerId",
                        column: x => x.PassengerId,
                        principalTable: "passengers",
                        principalColumn: "AadharNo",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tickets_seats_SeatNo",
                        column: x => x.SeatNo,
                        principalTable: "seats",
                        principalColumn: "SeatNo",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tickets_stations_FromStationCode",
                        column: x => x.FromStationCode,
                        principalTable: "stations",
                        principalColumn: "StationCode",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_tickets_stations_ToStationCode",
                        column: x => x.ToStationCode,
                        principalTable: "stations",
                        principalColumn: "StationCode",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_tickets_trains_TrainNo",
                        column: x => x.TrainNo,
                        principalTable: "trains",
                        principalColumn: "TrainNo",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "train_schedules",
                columns: table => new
                {
                    StopNo = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    AAT = table.Column<TimeSpan>(type: "interval", nullable: true),
                    ADT = table.Column<TimeSpan>(type: "interval", nullable: true),
                    TrainNo = table.Column<int>(type: "integer", maxLength: 10, nullable: false),
                    StationCode = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_train_schedules", x => x.StopNo);
                    table.ForeignKey(
                        name: "FK_train_schedules_stations_StationCode",
                        column: x => x.StationCode,
                        principalTable: "stations",
                        principalColumn: "StationCode",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_train_schedules_trains_TrainNo",
                        column: x => x.TrainNo,
                        principalTable: "trains",
                        principalColumn: "TrainNo",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_act_coaches_CoachNo",
                table: "act_coaches",
                column: "CoachNo");

            migrationBuilder.CreateIndex(
                name: "IX_passengers_UserId",
                table: "passengers",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_tickets_CoachNo",
                table: "tickets",
                column: "CoachNo");

            migrationBuilder.CreateIndex(
                name: "IX_tickets_FromStationCode",
                table: "tickets",
                column: "FromStationCode");

            migrationBuilder.CreateIndex(
                name: "IX_tickets_PassengerId",
                table: "tickets",
                column: "PassengerId");

            migrationBuilder.CreateIndex(
                name: "IX_tickets_SeatNo",
                table: "tickets",
                column: "SeatNo");

            migrationBuilder.CreateIndex(
                name: "IX_tickets_ToStationCode",
                table: "tickets",
                column: "ToStationCode");

            migrationBuilder.CreateIndex(
                name: "IX_tickets_TrainNo",
                table: "tickets",
                column: "TrainNo");

            migrationBuilder.CreateIndex(
                name: "IX_tickets_UserId",
                table: "tickets",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_train_schedules_StationCode",
                table: "train_schedules",
                column: "StationCode");

            migrationBuilder.CreateIndex(
                name: "IX_train_schedules_TrainNo",
                table: "train_schedules",
                column: "TrainNo");

            migrationBuilder.CreateIndex(
                name: "IX_trainroutes_EndStationCode",
                table: "trainroutes",
                column: "EndStationCode");

            migrationBuilder.CreateIndex(
                name: "IX_trainroutes_StartStationCode",
                table: "trainroutes",
                column: "StartStationCode");

            migrationBuilder.CreateIndex(
                name: "IX_trains_RouteNo",
                table: "trains",
                column: "RouteNo");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "act_coaches");

            migrationBuilder.DropTable(
                name: "tickets");

            migrationBuilder.DropTable(
                name: "train_schedules");

            migrationBuilder.DropTable(
                name: "coaches");

            migrationBuilder.DropTable(
                name: "passengers");

            migrationBuilder.DropTable(
                name: "seats");

            migrationBuilder.DropTable(
                name: "trains");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "trainroutes");

            migrationBuilder.DropTable(
                name: "stations");
        }
    }
}
