using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;
using Pgvector;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace NerdHerdApi.Migrations
{
    /// <inheritdoc />
    public partial class InitialModelsAndConfigurationsCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("Npgsql:PostgresExtension:vector", ",,");

            migrationBuilder.CreateTable(
                name: "domains",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()"),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()"),
                    name = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_domains", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "herds",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()"),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()"),
                    name = table.Column<string>(type: "text", nullable: false),
                    description = table.Column<string>(type: "character varying(512)", maxLength: 512, nullable: false),
                    embedding = table.Column<Vector>(type: "vector(1536)", nullable: true),
                    rules = table.Column<string>(type: "character varying(4096)", maxLength: 4096, nullable: true),
                    allow_nsfw = table.Column<bool>(type: "boolean", nullable: false),
                    uploaded_image_url = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_herds", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "nerds",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()"),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()"),
                    gender = table.Column<int>(type: "integer", nullable: false),
                    uploaded_avatar_url = table.Column<string>(type: "text", nullable: true),
                    default_avatar_num = table.Column<int>(type: "integer", nullable: true),
                    nsfw_display = table.Column<int>(type: "integer", nullable: false),
                    UserName = table.Column<string>(type: "text", nullable: true),
                    NormalizedUserName = table.Column<string>(type: "text", nullable: true),
                    Email = table.Column<string>(type: "text", nullable: true),
                    NormalizedEmail = table.Column<string>(type: "text", nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "boolean", nullable: false),
                    PasswordHash = table.Column<string>(type: "text", nullable: true),
                    SecurityStamp = table.Column<string>(type: "text", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "text", nullable: true),
                    PhoneNumber = table.Column<string>(type: "text", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "boolean", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "boolean", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "boolean", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_nerds", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "fields",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()"),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()"),
                    name = table.Column<string>(type: "text", nullable: false),
                    embedding = table.Column<Vector>(type: "vector(1536)", nullable: true),
                    domain_id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_fields", x => x.id);
                    table.ForeignKey(
                        name: "FK_fields_domains_domain_id",
                        column: x => x.domain_id,
                        principalTable: "domains",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "herd_nerds",
                columns: table => new
                {
                    nerd_id = table.Column<string>(type: "text", nullable: false),
                    herd_id = table.Column<int>(type: "integer", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()"),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()"),
                    role = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_herd_nerds", x => new { x.nerd_id, x.herd_id });
                    table.ForeignKey(
                        name: "FK_herd_nerds_herds_herd_id",
                        column: x => x.herd_id,
                        principalTable: "herds",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_herd_nerds_nerds_nerd_id",
                        column: x => x.nerd_id,
                        principalTable: "nerds",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "insights",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()"),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()"),
                    title = table.Column<string>(type: "character varying(192)", maxLength: 192, nullable: false),
                    text = table.Column<string>(type: "character varying(4096)", maxLength: 4096, nullable: true),
                    embedding = table.Column<Vector>(type: "vector(1536)", nullable: true),
                    uploaded_image_url = table.Column<string>(type: "text", nullable: true),
                    is_edited = table.Column<bool>(type: "boolean", nullable: false),
                    is_nsfw = table.Column<bool>(type: "boolean", nullable: false),
                    is_autoflagged_nsfw = table.Column<bool>(type: "boolean", nullable: false),
                    nsfw_confidence_score = table.Column<float>(type: "real", nullable: true),
                    status = table.Column<int>(type: "integer", nullable: false),
                    removed_reason = table.Column<string>(type: "character varying(512)", maxLength: 512, nullable: true),
                    removed_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    nerd_id = table.Column<string>(type: "text", nullable: true),
                    herd_id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_insights", x => x.id);
                    table.ForeignKey(
                        name: "FK_insights_herds_herd_id",
                        column: x => x.herd_id,
                        principalTable: "herds",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_insights_nerds_nerd_id",
                        column: x => x.nerd_id,
                        principalTable: "nerds",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "herd_fields",
                columns: table => new
                {
                    herd_id = table.Column<int>(type: "integer", nullable: false),
                    field_id = table.Column<int>(type: "integer", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()"),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_herd_fields", x => new { x.herd_id, x.field_id });
                    table.ForeignKey(
                        name: "FK_herd_fields_fields_field_id",
                        column: x => x.field_id,
                        principalTable: "fields",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_herd_fields_herds_herd_id",
                        column: x => x.herd_id,
                        principalTable: "herds",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "topics",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()"),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()"),
                    name = table.Column<string>(type: "text", nullable: false),
                    embedding = table.Column<Vector>(type: "vector(1536)", nullable: true),
                    field_id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_topics", x => x.id);
                    table.ForeignKey(
                        name: "FK_topics_fields_field_id",
                        column: x => x.field_id,
                        principalTable: "fields",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "bans",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()"),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()"),
                    reason = table.Column<string>(type: "text", nullable: false),
                    ban_duration = table.Column<int>(type: "integer", nullable: false),
                    nerd_id = table.Column<string>(type: "text", nullable: false),
                    herd_id = table.Column<int>(type: "integer", nullable: false),
                    moderator_id = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_bans", x => x.id);
                    table.ForeignKey(
                        name: "FK_bans_herd_nerds_nerd_id_herd_id",
                        columns: x => new { x.nerd_id, x.herd_id },
                        principalTable: "herd_nerds",
                        principalColumns: new[] { "nerd_id", "herd_id" },
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_bans_nerds_moderator_id",
                        column: x => x.moderator_id,
                        principalTable: "nerds",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "role_demotions",
                columns: table => new
                {
                    herd_nerd_id = table.Column<int>(type: "integer", nullable: false),
                    moderator_id = table.Column<string>(type: "text", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()"),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()"),
                    HerdNerdNerdId = table.Column<string>(type: "text", nullable: false),
                    HerdNerdHerdId = table.Column<int>(type: "integer", nullable: false),
                    NerdId = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_role_demotions", x => new { x.herd_nerd_id, x.moderator_id });
                    table.ForeignKey(
                        name: "FK_role_demotions_herd_nerds_HerdNerdNerdId_HerdNerdHerdId",
                        columns: x => new { x.HerdNerdNerdId, x.HerdNerdHerdId },
                        principalTable: "herd_nerds",
                        principalColumns: new[] { "nerd_id", "herd_id" },
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_role_demotions_nerds_NerdId",
                        column: x => x.NerdId,
                        principalTable: "nerds",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_role_demotions_nerds_moderator_id",
                        column: x => x.moderator_id,
                        principalTable: "nerds",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "role_promotions",
                columns: table => new
                {
                    herd_nerd_id = table.Column<int>(type: "integer", nullable: false),
                    moderator_id = table.Column<string>(type: "text", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()"),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()"),
                    HerdNerdNerdId = table.Column<string>(type: "text", nullable: false),
                    HerdNerdHerdId = table.Column<int>(type: "integer", nullable: false),
                    NerdId = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_role_promotions", x => new { x.herd_nerd_id, x.moderator_id });
                    table.ForeignKey(
                        name: "FK_role_promotions_herd_nerds_HerdNerdNerdId_HerdNerdHerdId",
                        columns: x => new { x.HerdNerdNerdId, x.HerdNerdHerdId },
                        principalTable: "herd_nerds",
                        principalColumns: new[] { "nerd_id", "herd_id" },
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_role_promotions_nerds_NerdId",
                        column: x => x.NerdId,
                        principalTable: "nerds",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_role_promotions_nerds_moderator_id",
                        column: x => x.moderator_id,
                        principalTable: "nerds",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "insight_reactions",
                columns: table => new
                {
                    nerd_id = table.Column<string>(type: "text", nullable: false),
                    insight_id = table.Column<int>(type: "integer", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()"),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()"),
                    reaction = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_insight_reactions", x => new { x.nerd_id, x.insight_id });
                    table.ForeignKey(
                        name: "FK_insight_reactions_insights_insight_id",
                        column: x => x.insight_id,
                        principalTable: "insights",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_insight_reactions_nerds_nerd_id",
                        column: x => x.nerd_id,
                        principalTable: "nerds",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "notes",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()"),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()"),
                    comment = table.Column<string>(type: "character varying(2048)", maxLength: 2048, nullable: false),
                    is_edited = table.Column<bool>(type: "boolean", nullable: false),
                    is_auto_flagged_nsfw = table.Column<bool>(type: "boolean", nullable: false),
                    nsfw_confidence_score = table.Column<float>(type: "real", nullable: false),
                    nerd_id = table.Column<string>(type: "text", nullable: true),
                    insight_id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_notes", x => x.id);
                    table.ForeignKey(
                        name: "FK_notes_insights_insight_id",
                        column: x => x.insight_id,
                        principalTable: "insights",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_notes_nerds_nerd_id",
                        column: x => x.nerd_id,
                        principalTable: "nerds",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "insight_topics",
                columns: table => new
                {
                    insight_id = table.Column<int>(type: "integer", nullable: false),
                    topic_id = table.Column<int>(type: "integer", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()"),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_insight_topics", x => new { x.insight_id, x.topic_id });
                    table.ForeignKey(
                        name: "FK_insight_topics_insights_insight_id",
                        column: x => x.insight_id,
                        principalTable: "insights",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_insight_topics_topics_topic_id",
                        column: x => x.topic_id,
                        principalTable: "topics",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "InsightTopic",
                columns: table => new
                {
                    InsightsId = table.Column<int>(type: "integer", nullable: false),
                    TopicsId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InsightTopic", x => new { x.InsightsId, x.TopicsId });
                    table.ForeignKey(
                        name: "FK_InsightTopic_insights_InsightsId",
                        column: x => x.InsightsId,
                        principalTable: "insights",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_InsightTopic_topics_TopicsId",
                        column: x => x.TopicsId,
                        principalTable: "topics",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "note_reactions",
                columns: table => new
                {
                    nerd_id = table.Column<string>(type: "text", nullable: false),
                    note_id = table.Column<int>(type: "integer", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()"),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()"),
                    reaction = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_note_reactions", x => new { x.nerd_id, x.note_id });
                    table.ForeignKey(
                        name: "FK_note_reactions_nerds_nerd_id",
                        column: x => x.nerd_id,
                        principalTable: "nerds",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_note_reactions_notes_note_id",
                        column: x => x.note_id,
                        principalTable: "notes",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "domains",
                columns: new[] { "id", "name" },
                values: new object[,]
                {
                    { 1, "Computing, Data & AI" },
                    { 2, "Physical Sciences & Engineering" },
                    { 3, "Health, Medicine & Human Performance" },
                    { 4, "Mathematics & Logic" },
                    { 5, "Humanities, Philosophy & Culture" },
                    { 6, "Social Sciences, Economics & Governance" },
                    { 7, "Creative Arts & Design" },
                    { 8, "Art + Tech" },
                    { 9, "Education, Pedagogy" },
                    { 10, "Entrepreneurship, Craft & Practical Innovation" },
                    { 11, "Sport & Exercise Sciences" }
                });

            migrationBuilder.InsertData(
                table: "fields",
                columns: new[] { "id", "domain_id", "embedding", "name" },
                values: new object[,]
                {
                    { 1, 1, null, "Technology & Computing" },
                    { 2, 1, null, "AI & Machine Learning" },
                    { 3, 1, null, "Software Engineering" },
                    { 4, 1, null, "System Design & Engineering" },
                    { 5, 1, null, "Cybersecurity & Privacy" },
                    { 6, 1, null, "Data Science & Analytics" },
                    { 7, 1, null, "Space & Astronomy" },
                    { 8, 1, null, "Engineering & Making" },
                    { 9, 2, null, "Physics & Astronomy" },
                    { 10, 2, null, "Chemistry & Materials Science" },
                    { 11, 2, null, "Biological & Life Sciences" },
                    { 12, 2, null, "Mechanical, Aerospace & Robotics" },
                    { 13, 2, null, "Civil Engineering" },
                    { 14, 2, null, "Construction Engineering" },
                    { 15, 2, null, "Nuclear Engineering" },
                    { 16, 2, null, "Biomedical Engineering" },
                    { 17, 3, null, "Clinical & Translational Medicine" },
                    { 18, 3, null, "Cognitive Science & Neuroscience" },
                    { 19, 3, null, "Human Factors & Ergonomics" },
                    { 20, 3, null, "Pharmacology" },
                    { 21, 4, null, "Pure & Applied Mathematics" },
                    { 22, 4, null, "Logic" },
                    { 23, 4, null, "Mathematical Computation & Complexity" },
                    { 24, 4, null, "Probability & Statistics" },
                    { 25, 5, null, "Philosophy" },
                    { 26, 5, null, "History & Historiography" },
                    { 27, 5, null, "Literature & Rhetoric" },
                    { 28, 5, null, "Ethics" },
                    { 29, 5, null, "Linguistics" },
                    { 30, 5, null, "Religion" },
                    { 31, 5, null, "Myth & Worldviews" },
                    { 32, 6, null, "Economics & Markets" },
                    { 33, 6, null, "Sociology & Anthropology" },
                    { 34, 6, null, "Political Science, Law & Policy" },
                    { 35, 6, null, "Psychology & Behavioral Science" },
                    { 36, 7, null, "Visual & Fine Arts" },
                    { 37, 7, null, "Music & Sound Arts" },
                    { 38, 7, null, "Film Theater & Performing Arts" },
                    { 39, 7, null, "Industrial, Spatial & Graphic Design" },
                    { 40, 7, null, "Architecture" },
                    { 41, 8, null, "Creative Coding & Generative Art" },
                    { 42, 8, null, "XR, Games & Interactive Design" },
                    { 43, 8, null, "Digital Humanities" },
                    { 44, 8, null, "Computational Social Science" },
                    { 45, 8, null, "Bio-Art & Design Fiction" },
                    { 46, 9, null, "Learning Science & Pedagogy" },
                    { 47, 9, null, "EdTech & Personal Knowledge Management" },
                    { 48, 9, null, "Research Methods & Meta-Science" },
                    { 49, 10, null, "Venture, Product & Strategy" },
                    { 50, 10, null, "Maker Culture & Field Craft" },
                    { 51, 11, null, "Exercise Physiology & Conditioning" },
                    { 52, 11, null, "Biomechanics & Movement Analysis" },
                    { 53, 11, null, "Sports Medicine, Recovery & Injury Prevention" },
                    { 54, 11, null, "Sports Nutrition & Ergogenics" },
                    { 55, 11, null, "Sport Psychology & Motor Learning" },
                    { 56, 11, null, "Sports Analytics, Tech & Coaching" }
                });

            migrationBuilder.InsertData(
                table: "topics",
                columns: new[] { "id", "embedding", "field_id", "name" },
                values: new object[,]
                {
                    { 1, null, 1, "Computing Basics & Digital Literacy" },
                    { 2, null, 1, "Hardware & Microprocessors" },
                    { 3, null, 1, "Operating Systems & Kernels" },
                    { 4, null, 1, "Networking & Protocols" },
                    { 5, null, 1, "Quantum Computing" },
                    { 6, null, 1, "Human-Computer Interaction" },
                    { 7, null, 1, "Open-Source Ecosystems" },
                    { 8, null, 1, "Cross-Disciplinary & Wildcard" },
                    { 9, null, 1, "Tech Memes & Humor" },
                    { 10, null, 2, "ML Fundamentals & Intuition" },
                    { 11, null, 2, "Reinforcement Learning" },
                    { 12, null, 2, "Neural Networks & Deep Learning" },
                    { 13, null, 2, "Foundation Models & LLMs" },
                    { 14, null, 2, "Computer Vision" },
                    { 15, null, 2, "Natural Language Processing" },
                    { 16, null, 2, "AI Alignment & Safety" },
                    { 17, null, 2, "Edge AI & TinyML" },
                    { 18, null, 2, "Cross-Disciplinary & Wildcard" },
                    { 19, null, 2, "AI & ML Memes & Humor" },
                    { 20, null, 3, "Programming Basics & First Steps" },
                    { 21, null, 3, "Compilers & Runtimes" },
                    { 22, null, 3, "API Design & Protocols" },
                    { 23, null, 3, "Testing & Formal Verification" },
                    { 24, null, 3, "Developer Experience & Tooling" },
                    { 25, null, 3, "Clean Architecture & Patterns" },
                    { 26, null, 3, "Web & Mobile Engineering" },
                    { 27, null, 3, "Cross-Disciplinary & Wildcard" },
                    { 28, null, 3, "Dev Memes & Humor" },
                    { 29, null, 4, "Client-Server & Scaling Basics" },
                    { 30, null, 4, "Distributed Systems" },
                    { 31, null, 4, "High Availability & Fault Tolerance" },
                    { 32, null, 4, "Database Internals & Storage" },
                    { 33, null, 4, "Event-Driven Architecture" },
                    { 34, null, 4, "DevOps, CI/CD & Observability" },
                    { 35, null, 4, "Cloud & Edge Infrastructure" },
                    { 36, null, 4, "Cross-Disciplinary & Wildcard" },
                    { 37, null, 4, "Systems & Outage Memes" },
                    { 38, null, 5, "Everyday Digital Safety & Hygiene" },
                    { 39, null, 5, "Applied Cryptography" },
                    { 40, null, 5, "Threat Modeling & AppSec" },
                    { 41, null, 5, "Zero-Trust Architecture" },
                    { 42, null, 5, "Reverse Engineering & Malware Analysis" },
                    { 43, null, 5, "Differential Privacy & Anonymity" },
                    { 44, null, 5, "Hardware & Firmware Security" },
                    { 45, null, 5, "Cross-Disciplinary & Wildcard" },
                    { 46, null, 5, "Security Memes & Humor" },
                    { 47, null, 6, "Spreadsheets, Charts & Data Literacy" },
                    { 48, null, 6, "Causal Inference" },
                    { 49, null, 6, "Time-Series Forecasting" },
                    { 50, null, 6, "Data Visualization & Storytelling" },
                    { 51, null, 6, "Data Engineering & Pipelines" },
                    { 52, null, 6, "Information Retrieval & Search" },
                    { 53, null, 6, "Geospatial Analytics" },
                    { 54, null, 6, "Cross-Disciplinary & Wildcard" },
                    { 55, null, 6, "Data Memes & Humor" },
                    { 56, null, 7, "Stargazing & Solar System Basics" },
                    { 57, null, 7, "Orbital Mechanics & Astrodynamics" },
                    { 58, null, 7, "Spacecraft & Satellite Engineering" },
                    { 59, null, 7, "Exoplanets & Astrobiology" },
                    { 60, null, 7, "Observational Astronomy" },
                    { 61, null, 7, "Space Exploration & Habitation" },
                    { 62, null, 7, "Cross-Disciplinary & Wildcard" },
                    { 63, null, 7, "Space & Astronomy Memes" },
                    { 64, null, 8, "Basic Circuits & Starter Kits" },
                    { 65, null, 8, "Embedded Systems & Microcontrollers" },
                    { 66, null, 8, "PCB Design & Electronics" },
                    { 67, null, 8, "3D Printing & Rapid Prototyping" },
                    { 68, null, 8, "CNC & Digital Fabrication" },
                    { 69, null, 8, "Open-Source Hardware" },
                    { 70, null, 8, "Cross-Disciplinary & Wildcard" },
                    { 71, null, 8, "Maker & Hardware Memes" },
                    { 72, null, 9, "Newtonian Mechanics & Everyday Physics" },
                    { 73, null, 9, "Quantum Mechanics & Field Theory" },
                    { 74, null, 9, "Astrophysics & Cosmology" },
                    { 75, null, 9, "Condensed Matter Physics" },
                    { 76, null, 9, "Optics, Lasers & Photonics" },
                    { 77, null, 9, "Particle & High-Energy Physics" },
                    { 78, null, 9, "Fluid Dynamics & Thermodynamics" },
                    { 79, null, 9, "Cross-Disciplinary & Wildcard" },
                    { 80, null, 9, "Physics Memes & Humor" },
                    { 81, null, 10, "Everyday Chemistry & Periodic Basics" },
                    { 82, null, 10, "Polymers & Soft Matter" },
                    { 83, null, 10, "Nanomaterials & Metamaterials" },
                    { 84, null, 10, "Electrochemistry & Battery Tech" },
                    { 85, null, 10, "Catalysis & Green Chemistry" },
                    { 86, null, 10, "Organic & Medicinal Synthesis" },
                    { 87, null, 10, "Computational Chemistry" },
                    { 88, null, 10, "Cross-Disciplinary & Wildcard" },
                    { 89, null, 10, "Chem & Materials Memes" },
                    { 90, null, 11, "Cell Biology & Natural History Basics" },
                    { 91, null, 11, "Synthetic Biology" },
                    { 92, null, 11, "Genomics & Epigenetics" },
                    { 93, null, 11, "Computational Biology & Bioinformatics" },
                    { 94, null, 11, "Microbiology & Microbiomes" },
                    { 95, null, 11, "Ecology & Conservation Biology" },
                    { 96, null, 11, "Evolutionary Biology" },
                    { 97, null, 11, "Cross-Disciplinary & Wildcard" },
                    { 98, null, 11, "Bio & Lab Memes" },
                    { 99, null, 12, "Simple Machines & Flight Basics" },
                    { 100, null, 12, "Autonomous Systems & SLAM" },
                    { 101, null, 12, "Propulsion & Aerodynamics" },
                    { 102, null, 12, "Mechatronics & Actuators" },
                    { 103, null, 12, "Soft & Bio-Inspired Robotics" },
                    { 104, null, 12, "Control Theory & Dynamics" },
                    { 105, null, 12, "CAD, FEA & Simulation" },
                    { 106, null, 12, "Cross-Disciplinary & Wildcard" },
                    { 107, null, 12, "Robotics & MechE Memes" },
                    { 108, null, 13, "Structures, Bridges & Infrastructure Basics" },
                    { 109, null, 13, "Structural Analysis & Seismic Design" },
                    { 110, null, 13, "Geotechnical & Foundation Engineering" },
                    { 111, null, 13, "Transportation & Transit Systems" },
                    { 112, null, 13, "Water Resources & Hydrology" },
                    { 113, null, 13, "Environmental & Sanitation Engineering" },
                    { 114, null, 13, "Cross-Disciplinary & Wildcard" },
                    { 115, null, 13, "Civil Engineering Memes" },
                    { 116, null, 14, "Building Information Modeling (BIM)" },
                    { 117, null, 14, "Sustainable & Green Building Materials" },
                    { 118, null, 14, "Modular & Prefabricated Construction" },
                    { 119, null, 14, "Construction Automation & Site Tech" },
                    { 120, null, 14, "Project Scheduling & Cost Estimation" },
                    { 121, null, 14, "Cross-Disciplinary & Wildcard" },
                    { 122, null, 14, "Construction & Site Memes" },
                    { 123, null, 15, "How Atoms & Reactors Work (Basics)" },
                    { 124, null, 15, "Fission Reactor Design & SMRs" },
                    { 125, null, 15, "Nuclear Fusion & Plasma Physics" },
                    { 126, null, 15, "Radiation Protection & Shielding" },
                    { 127, null, 15, "Nuclear Fuel Cycles & Waste Management" },
                    { 128, null, 15, "Medical Isotopes & Radiotherapy" },
                    { 129, null, 15, "Cross-Disciplinary & Wildcard" },
                    { 130, null, 15, "Nuclear & Reactor Memes" },
                    { 131, null, 16, "Medical Imaging & Instrumentation" },
                    { 132, null, 16, "Biomaterials & Tissue Engineering" },
                    { 133, null, 16, "Prosthetics & Neural Interfaces" },
                    { 134, null, 16, "Biosensors & Lab-on-a-Chip" },
                    { 135, null, 16, "Biomedical Signal Processing" },
                    { 136, null, 16, "Cross-Disciplinary & Wildcard" },
                    { 137, null, 16, "BioMed Memes & Humor" },
                    { 138, null, 17, "Human Body & Health Literacy Basics" },
                    { 139, null, 17, "Precision & Genomic Medicine" },
                    { 140, null, 17, "Diagnostics & Pathology" },
                    { 141, null, 17, "Immunology & Vaccinology" },
                    { 142, null, 17, "Infectious Disease & Epidemiology" },
                    { 143, null, 17, "Clinical Trials & Evidence-Based Medicine" },
                    { 144, null, 17, "Global & Public Health" },
                    { 145, null, 17, "Cross-Disciplinary & Wildcard" },
                    { 146, null, 17, "Med & Clinical Memes" },
                    { 147, null, 18, "How the Brain Works (Intro & Basics)" },
                    { 148, null, 18, "Perception & Attention" },
                    { 149, null, 18, "Memory & Neuroplasticity" },
                    { 150, null, 18, "Computational Neuroscience" },
                    { 151, null, 18, "Decision-Making & Cognitive Biases" },
                    { 152, null, 18, "Consciousness Studies" },
                    { 153, null, 18, "Neuroimaging & Electrophysiology" },
                    { 154, null, 18, "Cross-Disciplinary & Wildcard" },
                    { 155, null, 18, "Neuro & CogSci Memes" },
                    { 156, null, 19, "Cognitive Load & Interface Design" },
                    { 157, null, 19, "Assistive & Accessible Technology" },
                    { 158, null, 19, "Wearables & Biometric Monitoring" },
                    { 159, null, 19, "Physical Ergonomics & Workplace Design" },
                    { 160, null, 19, "Safety Engineering & Human Error" },
                    { 161, null, 19, "Cross-Disciplinary & Wildcard" },
                    { 162, null, 19, "Ergonomics & UX Memes" },
                    { 163, null, 20, "How Medicines Work (Basics)" },
                    { 164, null, 20, "Pharmacokinetics & Pharmacodynamics" },
                    { 165, null, 20, "Drug Discovery & Molecular Docking" },
                    { 166, null, 20, "Neuropharmacology & Psychotropics" },
                    { 167, null, 20, "Toxicology & Adverse Drug Reactions" },
                    { 168, null, 20, "Targeted Drug Delivery Systems" },
                    { 169, null, 20, "Cross-Disciplinary & Wildcard" },
                    { 170, null, 20, "Pharmacology Memes & Humor" },
                    { 171, null, 21, "Arithmetic, Algebra & Geometry Basics" },
                    { 172, null, 21, "Topology & Differential Geometry" },
                    { 173, null, 21, "Abstract Algebra & Number Theory" },
                    { 174, null, 21, "Graph Theory & Combinatorics" },
                    { 175, null, 21, "Linear Algebra & Optimization" },
                    { 176, null, 21, "Differential Equations & Dynamical Systems" },
                    { 177, null, 21, "Category Theory" },
                    { 178, null, 21, "Cross-Disciplinary & Wildcard" },
                    { 179, null, 21, "Math Memes & Humor" },
                    { 180, null, 22, "Everyday Reasoning & Deductive Basics" },
                    { 181, null, 22, "Formal & Symbolic Logic" },
                    { 182, null, 22, "Modal & Temporal Logic" },
                    { 183, null, 22, "Set Theory & Foundations of Math" },
                    { 184, null, 22, "Type Theory & Proof Assistants" },
                    { 185, null, 22, "Model Theory & Proof Theory" },
                    { 186, null, 22, "Cross-Disciplinary & Wildcard" },
                    { 187, null, 22, "Logic Memes & Paradoxes" },
                    { 188, null, 23, "Algorithms & Problem-Solving Basics" },
                    { 189, null, 23, "Computability & Automata Theory" },
                    { 190, null, 23, "Computational Complexity Classes" },
                    { 191, null, 23, "Algorithmic Game Theory" },
                    { 192, null, 23, "Information Theory & Coding" },
                    { 193, null, 23, "Numerical Analysis & Scientific Computing" },
                    { 194, null, 23, "Cross-Disciplinary & Wildcard" },
                    { 195, null, 23, "Complexity & Algo Memes" },
                    { 196, null, 24, "Chance, Averages & Everyday Stats" },
                    { 197, null, 24, "Bayesian Inference" },
                    { 198, null, 24, "Stochastic Processes & Markov Chains" },
                    { 199, null, 24, "Experimental Design & Hypothesis Testing" },
                    { 200, null, 24, "Multivariate & Nonparametric Statistics" },
                    { 201, null, 24, "Monte Carlo Methods" },
                    { 202, null, 24, "Cross-Disciplinary & Wildcard" },
                    { 203, null, 24, "Stats & P-Value Memes" },
                    { 204, null, 25, "Intro to Philosophy & Big Questions" },
                    { 205, null, 25, "Epistemology" },
                    { 206, null, 25, "Philosophy of Science & Tech" },
                    { 207, null, 25, "Metaphysics & Ontology" },
                    { 208, null, 25, "Philosophy of Mind" },
                    { 209, null, 25, "Aesthetics" },
                    { 210, null, 25, "Political & Social Philosophy" },
                    { 211, null, 25, "Cross-Disciplinary & Wildcard" },
                    { 212, null, 25, "Philosophy Memes & Humor" },
                    { 213, null, 26, "History of Science & Technology" },
                    { 214, null, 26, "Intellectual & Cultural History" },
                    { 215, null, 26, "Archival & Historiographical Methods" },
                    { 216, null, 26, "Oral History & Memory" },
                    { 217, null, 26, "Global & Comparative History" },
                    { 218, null, 26, "Cross-Disciplinary & Wildcard" },
                    { 219, null, 26, "History Memes & Humor" },
                    { 220, null, 27, "Reading, Storytelling & Writing Basics" },
                    { 221, null, 27, "Comparative Literature" },
                    { 222, null, 27, "Narratology & Poetics" },
                    { 223, null, 27, "Rhetoric & Argumentation" },
                    { 224, null, 27, "Speculative & Sci-Fi Literature" },
                    { 225, null, 27, "Technical & Scientific Writing" },
                    { 226, null, 27, "Cross-Disciplinary & Wildcard" },
                    { 227, null, 27, "Literary & Book Memes" },
                    { 228, null, 28, "Everyday Moral Dilemmas & Basics" },
                    { 229, null, 28, "AI & Algorithmic Ethics" },
                    { 230, null, 28, "Bioethics & Medical Ethics" },
                    { 231, null, 28, "Environmental & Climate Ethics" },
                    { 232, null, 28, "Normative Ethics & Metaethics" },
                    { 233, null, 28, "Research Integrity & Academic Ethics" },
                    { 234, null, 28, "Cross-Disciplinary & Wildcard" },
                    { 235, null, 28, "Ethics Dilemmas & Humor" },
                    { 236, null, 29, "How Languages Work (Intro & Basics)" },
                    { 237, null, 29, "Syntax, Semantics & Pragmatics" },
                    { 238, null, 29, "Phonetics & Phonology" },
                    { 239, null, 29, "Sociolinguistics & Dialectology" },
                    { 240, null, 29, "Historical & Comparative Linguistics" },
                    { 241, null, 29, "Psycholinguistics & Language Acquisition" },
                    { 242, null, 29, "Translation & Localization Studies" },
                    { 243, null, 29, "Cross-Disciplinary & Wildcard" },
                    { 244, null, 29, "Linguistics & Wordplay Memes" },
                    { 245, null, 30, "Comparative Religion" },
                    { 246, null, 30, "Sacred Texts & Hermeneutics" },
                    { 247, null, 30, "Theology & Philosophical Traditions" },
                    { 248, null, 30, "Sociology & Anthropology of Religion" },
                    { 249, null, 30, "Ritual, Liturgy & Mysticism" },
                    { 250, null, 30, "Cross-Disciplinary & Wildcard" },
                    { 251, null, 30, "Religion & Theology Humor" },
                    { 252, null, 31, "Comparative Mythology & Folklore" },
                    { 253, null, 31, "Symbolism & Archetypes" },
                    { 254, null, 31, "Cosmologies & Origin Narratives" },
                    { 255, null, 31, "Indigenous Knowledge & Worldviews" },
                    { 256, null, 31, "Secularism & Modern Mythmaking" },
                    { 257, null, 31, "Cross-Disciplinary & Wildcard" },
                    { 258, null, 31, "Mythology & Lore Memes" },
                    { 259, null, 32, "Personal Finance & Econ Basics" },
                    { 260, null, 32, "Behavioral Economics" },
                    { 261, null, 32, "Mechanism & Market Design" },
                    { 262, null, 32, "Macroeconomics & Monetary Policy" },
                    { 263, null, 32, "Development & Emerging Markets" },
                    { 264, null, 32, "Econometrics" },
                    { 265, null, 32, "Economics of Innovation & Labor" },
                    { 266, null, 32, "Cross-Disciplinary & Wildcard" },
                    { 267, null, 32, "Econ Memes & Humor" },
                    { 268, null, 33, "Society & Culture Basics" },
                    { 269, null, 33, "Science & Technology Studies (STS)" },
                    { 270, null, 33, "Ethnography & Fieldwork" },
                    { 271, null, 33, "Social Networks & Institutions" },
                    { 272, null, 33, "Urban & Digital Anthropology" },
                    { 273, null, 33, "Cultural Evolution & Subcultures" },
                    { 274, null, 33, "Cross-Disciplinary & Wildcard" },
                    { 275, null, 33, "Sociology & Anthro Memes" },
                    { 276, null, 34, "Civics, Law & Policy Basics" },
                    { 277, null, 34, "Tech Regulation & AI Governance" },
                    { 278, null, 34, "Intellectual Property & Open Commons" },
                    { 279, null, 34, "Institutional & Constitutional Design" },
                    { 280, null, 34, "International Relations & Geopolitics" },
                    { 281, null, 34, "Public Policy Analysis" },
                    { 282, null, 34, "Cross-Disciplinary & Wildcard" },
                    { 283, null, 34, "Law, Policy & PolSci Memes" },
                    { 284, null, 35, "Everyday Psychology & Mind Basics" },
                    { 285, null, 35, "Social & Group Psychology" },
                    { 286, null, 35, "Developmental Psychology" },
                    { 287, null, 35, "Motivation, Habits & Behavior Change" },
                    { 288, null, 35, "Psychometrics & Personality" },
                    { 289, null, 35, "Clinical & Health Psychology" },
                    { 290, null, 35, "Cross-Disciplinary & Wildcard" },
                    { 291, null, 35, "Psych Memes & Humor" },
                    { 292, null, 36, "Drawing & Art Basics for Beginners" },
                    { 293, null, 36, "Painting, Drawing & Printmaking" },
                    { 294, null, 36, "Sculpture & Spatial Installation" },
                    { 295, null, 36, "Color Theory & Composition" },
                    { 296, null, 36, "Photography & Visual Storytelling" },
                    { 297, null, 36, "Art History, Criticism & Curation" },
                    { 298, null, 36, "Cross-Disciplinary & Wildcard" },
                    { 299, null, 36, "Art Memes & Humor" },
                    { 300, null, 37, "Rhythm, Melody & Music Basics" },
                    { 301, null, 37, "Music Theory & Composition" },
                    { 302, null, 37, "Sound Design, Synthesis & Foley" },
                    { 303, null, 37, "Audio DSP & Live Coding" },
                    { 304, null, 37, "Ethnomusicology" },
                    { 305, null, 37, "Acoustics & Psychoacoustics" },
                    { 306, null, 37, "Cross-Disciplinary & Wildcard" },
                    { 307, null, 37, "Music & Audio Memes" },
                    { 308, null, 38, "Screenwriting & Dramaturgy" },
                    { 309, null, 38, "Cinematography, Editing & Lighting" },
                    { 310, null, 38, "Choreography & Movement Arts" },
                    { 311, null, 38, "Stagecraft & Interactive Theater" },
                    { 312, null, 38, "Documentary & Non-Fiction Film" },
                    { 313, null, 38, "Cross-Disciplinary & Wildcard" },
                    { 314, null, 38, "Film & Stage Memes" },
                    { 315, null, 39, "Layout, Color & Design Basics" },
                    { 316, null, 39, "Typography & Editorial Systems" },
                    { 317, null, 39, "Product & Industrial Design" },
                    { 318, null, 39, "Design Systems & Visual Identity" },
                    { 319, null, 39, "Wayfinding & Environmental Graphics" },
                    { 320, null, 39, "Circular & Sustainable Design" },
                    { 321, null, 39, "Cross-Disciplinary & Wildcard" },
                    { 322, null, 39, "Design & Typography Memes" },
                    { 323, null, 40, "Parametric & Computational Architecture" },
                    { 324, null, 40, "Urban Design & Smart Cities" },
                    { 325, null, 40, "Vernacular & Bioclimatic Architecture" },
                    { 326, null, 40, "Spatial Theory & Architectural History" },
                    { 327, null, 40, "Landscape & Ecological Urbanism" },
                    { 328, null, 40, "Cross-Disciplinary & Wildcard" },
                    { 329, null, 40, "Architecture Memes & Humor" },
                    { 330, null, 41, "Visual Code & Beginner Sketches" },
                    { 331, null, 41, "Shaders, WebGL & 3D Graphics" },
                    { 332, null, 41, "Procedural Generation & Algorithmic Art" },
                    { 333, null, 41, "Interactive & Kinetic Installations" },
                    { 334, null, 41, "Projection Mapping & Light Art" },
                    { 335, null, 41, "Pen Plotters & Physical Output" },
                    { 336, null, 41, "Cross-Disciplinary & Wildcard" },
                    { 337, null, 41, "Creative Coding Memes" },
                    { 338, null, 42, "Indie Game Making & Design Basics" },
                    { 339, null, 42, "Game Mechanics & Systems Design" },
                    { 340, null, 42, "Virtual & Augmented Reality (VR/AR)" },
                    { 341, null, 42, "Worldbuilding & Narrative Design" },
                    { 342, null, 42, "Spatial Audio & Haptics" },
                    { 343, null, 42, "Serious Games & Educational Simulations" },
                    { 344, null, 42, "Cross-Disciplinary & Wildcard" },
                    { 345, null, 42, "XR & Game Dev Memes" },
                    { 346, null, 43, "Text Mining & Corpus Linguistics" },
                    { 347, null, 43, "Cultural Analytics" },
                    { 348, null, 43, "Historical GIS & Spatial Humanities" },
                    { 349, null, 43, "Digital Archives & Preservation" },
                    { 350, null, 43, "Critical Code & Software Studies" },
                    { 351, null, 43, "Cross-Disciplinary & Wildcard" },
                    { 352, null, 43, "Digital Humanities Memes" },
                    { 353, null, 44, "Agent-Based Modeling" },
                    { 354, null, 44, "Social Network Analysis" },
                    { 355, null, 44, "Computational Demography" },
                    { 356, null, 44, "Online Communities & Collective Behavior" },
                    { 357, null, 44, "Digital Trace Data & Ethics" },
                    { 358, null, 44, "Cross-Disciplinary & Wildcard" },
                    { 359, null, 44, "CompSocial Memes & Humor" },
                    { 360, null, 45, "Speculative Futures & Worldbuilding" },
                    { 361, null, 45, "Living Media & Biodesign" },
                    { 362, null, 45, "Mycelium & Grown Materials" },
                    { 363, null, 45, "Critical Design & Provotypes" },
                    { 364, null, 45, "Counter-Archives & Speculative Artifacts" },
                    { 365, null, 45, "Cross-Disciplinary & Wildcard" },
                    { 366, null, 45, "Speculative & Bio-Art Memes" },
                    { 367, null, 46, "Study Habits & Effective Learning Basics" },
                    { 368, null, 46, "Active & Inquiry-Based Learning" },
                    { 369, null, 46, "Curriculum & Instructional Design" },
                    { 370, null, 46, "Formative Assessment & Feedback" },
                    { 371, null, 46, "Cognitive Apprenticeship & Scaffolding" },
                    { 372, null, 46, "Peer Learning & Studio Critiques" },
                    { 373, null, 46, "Cross-Disciplinary & Wildcard" },
                    { 374, null, 46, "Academia & Classroom Memes" },
                    { 375, null, 47, "Spaced Repetition & Memory Systems" },
                    { 376, null, 47, "Zettelkasten & Networked Note-Taking" },
                    { 377, null, 47, "Interactive Explorable Explanations" },
                    { 378, null, 47, "Open Educational Resources (OER)" },
                    { 379, null, 47, "AI Tutors & Adaptive Learning" },
                    { 380, null, 47, "Cross-Disciplinary & Wildcard" },
                    { 381, null, 47, "Note-Taking & PKM Memes" },
                    { 382, null, 48, "How to Read Papers & Find Sources" },
                    { 383, null, 48, "Reproducibility & Open Science" },
                    { 384, null, 48, "Experimental & Survey Design" },
                    { 385, null, 48, "Peer Review & Publishing Reform" },
                    { 386, null, 48, "Systematic Reviews & Meta-Analysis" },
                    { 387, null, 48, "Qualitative Coding & Mixed Methods" },
                    { 388, null, 48, "Cross-Disciplinary & Wildcard" },
                    { 389, null, 48, "Peer Review & Research Memes" },
                    { 390, null, 49, "Idea Validation & First Projects" },
                    { 391, null, 49, "Problem Discovery & User Research" },
                    { 392, null, 49, "Product Strategy & Roadmapping" },
                    { 393, null, 49, "Bootstrapping & Indie Hacking" },
                    { 394, null, 49, "Social Enterprise & Non-Profits" },
                    { 395, null, 49, "Grants, Fellowships & R&D Funding" },
                    { 396, null, 49, "Cross-Disciplinary & Wildcard" },
                    { 397, null, 49, "Startup & Founder Memes" },
                    { 398, null, 50, "Hand Tools & Beginner Workshop Basics" },
                    { 399, null, 50, "Woodworking & Joinery" },
                    { 400, null, 50, "Metalworking & Machining" },
                    { 401, null, 50, "Textiles, Weaving & Soft Craft" },
                    { 402, null, 50, "DIY Lab & Studio Equipment" },
                    { 403, null, 50, "Repair, Right-to-Repair & Upcycling" },
                    { 404, null, 50, "Cross-Disciplinary & Wildcard" },
                    { 405, null, 50, "Workshop & DIY Memes" },
                    { 406, null, 51, "Beginner Fitness, Walking & Base Building" },
                    { 407, null, 51, "Aerobic & Anaerobic Thresholds" },
                    { 408, null, 51, "Strength & Hypertrophy Science" },
                    { 409, null, 51, "Periodization & Training Blocks" },
                    { 410, null, 51, "Endurance & VO2 Max Conditioning" },
                    { 411, null, 51, "Environmental Adaptation (Heat & Altitude)" },
                    { 412, null, 51, "Cross-Disciplinary & Wildcard" },
                    { 413, null, 51, "Conditioning & Gym Memes" },
                    { 414, null, 52, "Kinematics & Kinetics" },
                    { 415, null, 52, "Gait & Running Mechanics" },
                    { 416, null, 52, "Throwing, Jumping & Striking Mechanics" },
                    { 417, null, 52, "Motion Capture & Force Plate Analysis" },
                    { 418, null, 52, "Movement Efficiency & Footwear" },
                    { 419, null, 52, "Cross-Disciplinary & Wildcard" },
                    { 420, null, 52, "Biomechanics Memes & Humor" },
                    { 421, null, 53, "Tendon, Ligament & Joint Rehab" },
                    { 422, null, 53, "Load Management & Overtraining" },
                    { 423, null, 53, "Mobility & Warm-Up Protocols" },
                    { 424, null, 53, "Sleep & Autonomic Recovery" },
                    { 425, null, 53, "Concussion & Return-to-Play" },
                    { 426, null, 53, "Cross-Disciplinary & Wildcard" },
                    { 427, null, 53, "Sports Med & Rehab Memes" },
                    { 428, null, 54, "Macronutrient Timing & Energy Availability" },
                    { 429, null, 54, "Hydration & Electrolyte Balance" },
                    { 430, null, 54, "Evidence-Based Ergogenic Aids" },
                    { 431, null, 54, "Body Composition & Weight Management" },
                    { 432, null, 54, "Endurance Fueling & Gut Training" },
                    { 433, null, 54, "Cross-Disciplinary & Wildcard" },
                    { 434, null, 54, "Sports Nutrition Memes" },
                    { 435, null, 55, "Skill Acquisition & Motor Control" },
                    { 436, null, 55, "Attentional Focus & Flow States" },
                    { 437, null, 55, "Competitive Anxiety & Resilience" },
                    { 438, null, 55, "Pre-Performance Routines & Imagery" },
                    { 439, null, 55, "Team Cohesion & Coaching Dynamics" },
                    { 440, null, 55, "Cross-Disciplinary & Wildcard" },
                    { 441, null, 55, "Sport Psych Memes & Humor" },
                    { 442, null, 56, "GPS, IMU & Telemetry Tracking" },
                    { 443, null, 56, "Performance Testing & Profiling" },
                    { 444, null, 56, "Tactical & Match Video Analysis" },
                    { 445, null, 56, "Coaching Pedagogy & Practice Design" },
                    { 446, null, 56, "Talent Identification & Development" },
                    { 447, null, 56, "Cross-Disciplinary & Wildcard" },
                    { 448, null, 56, "Sports Analytics & Coaching Memes" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_bans_herd_id",
                table: "bans",
                column: "herd_id");

            migrationBuilder.CreateIndex(
                name: "IX_bans_moderator_id",
                table: "bans",
                column: "moderator_id");

            migrationBuilder.CreateIndex(
                name: "IX_bans_nerd_id",
                table: "bans",
                column: "nerd_id");

            migrationBuilder.CreateIndex(
                name: "IX_bans_nerd_id_herd_id",
                table: "bans",
                columns: new[] { "nerd_id", "herd_id" });

            migrationBuilder.CreateIndex(
                name: "IX_domains_name",
                table: "domains",
                column: "name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_fields_domain_id",
                table: "fields",
                column: "domain_id");

            migrationBuilder.CreateIndex(
                name: "IX_fields_embedding",
                table: "fields",
                column: "embedding")
                .Annotation("Npgsql:IndexMethod", "hnsw")
                .Annotation("Npgsql:IndexOperators", new[] { "vector_cosine_ops" });

            migrationBuilder.CreateIndex(
                name: "IX_fields_name",
                table: "fields",
                column: "name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_herd_fields_field_id",
                table: "herd_fields",
                column: "field_id");

            migrationBuilder.CreateIndex(
                name: "IX_herd_nerds_herd_id",
                table: "herd_nerds",
                column: "herd_id");

            migrationBuilder.CreateIndex(
                name: "IX_herds_embedding",
                table: "herds",
                column: "embedding")
                .Annotation("Npgsql:IndexMethod", "hnsw")
                .Annotation("Npgsql:IndexOperators", new[] { "vector_cosine_ops" });

            migrationBuilder.CreateIndex(
                name: "IX_herds_name",
                table: "herds",
                column: "name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_insight_reactions_insight_id",
                table: "insight_reactions",
                column: "insight_id");

            migrationBuilder.CreateIndex(
                name: "IX_insight_topics_topic_id",
                table: "insight_topics",
                column: "topic_id");

            migrationBuilder.CreateIndex(
                name: "IX_insights_embedding",
                table: "insights",
                column: "embedding")
                .Annotation("Npgsql:IndexMethod", "hnsw")
                .Annotation("Npgsql:IndexOperators", new[] { "vector_cosine_ops" });

            migrationBuilder.CreateIndex(
                name: "IX_insights_herd_id",
                table: "insights",
                column: "herd_id");

            migrationBuilder.CreateIndex(
                name: "IX_insights_nerd_id",
                table: "insights",
                column: "nerd_id");

            migrationBuilder.CreateIndex(
                name: "IX_InsightTopic_TopicsId",
                table: "InsightTopic",
                column: "TopicsId");

            migrationBuilder.CreateIndex(
                name: "IX_note_reactions_note_id",
                table: "note_reactions",
                column: "note_id");

            migrationBuilder.CreateIndex(
                name: "IX_notes_insight_id",
                table: "notes",
                column: "insight_id");

            migrationBuilder.CreateIndex(
                name: "IX_notes_nerd_id",
                table: "notes",
                column: "nerd_id");

            migrationBuilder.CreateIndex(
                name: "IX_role_demotions_HerdNerdNerdId_HerdNerdHerdId",
                table: "role_demotions",
                columns: new[] { "HerdNerdNerdId", "HerdNerdHerdId" });

            migrationBuilder.CreateIndex(
                name: "IX_role_demotions_moderator_id",
                table: "role_demotions",
                column: "moderator_id");

            migrationBuilder.CreateIndex(
                name: "IX_role_demotions_NerdId",
                table: "role_demotions",
                column: "NerdId");

            migrationBuilder.CreateIndex(
                name: "IX_role_promotions_HerdNerdNerdId_HerdNerdHerdId",
                table: "role_promotions",
                columns: new[] { "HerdNerdNerdId", "HerdNerdHerdId" });

            migrationBuilder.CreateIndex(
                name: "IX_role_promotions_moderator_id",
                table: "role_promotions",
                column: "moderator_id");

            migrationBuilder.CreateIndex(
                name: "IX_role_promotions_NerdId",
                table: "role_promotions",
                column: "NerdId");

            migrationBuilder.CreateIndex(
                name: "IX_topics_embedding",
                table: "topics",
                column: "embedding")
                .Annotation("Npgsql:IndexMethod", "hnsw")
                .Annotation("Npgsql:IndexOperators", new[] { "vector_cosine_ops" });

            migrationBuilder.CreateIndex(
                name: "IX_topics_field_id",
                table: "topics",
                column: "field_id");

            migrationBuilder.CreateIndex(
                name: "IX_topics_name_field_id",
                table: "topics",
                columns: new[] { "name", "field_id" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "bans");

            migrationBuilder.DropTable(
                name: "herd_fields");

            migrationBuilder.DropTable(
                name: "insight_reactions");

            migrationBuilder.DropTable(
                name: "insight_topics");

            migrationBuilder.DropTable(
                name: "InsightTopic");

            migrationBuilder.DropTable(
                name: "note_reactions");

            migrationBuilder.DropTable(
                name: "role_demotions");

            migrationBuilder.DropTable(
                name: "role_promotions");

            migrationBuilder.DropTable(
                name: "topics");

            migrationBuilder.DropTable(
                name: "notes");

            migrationBuilder.DropTable(
                name: "herd_nerds");

            migrationBuilder.DropTable(
                name: "fields");

            migrationBuilder.DropTable(
                name: "insights");

            migrationBuilder.DropTable(
                name: "domains");

            migrationBuilder.DropTable(
                name: "herds");

            migrationBuilder.DropTable(
                name: "nerds");
        }
    }
}
