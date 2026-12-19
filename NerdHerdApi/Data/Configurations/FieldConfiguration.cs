using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NerdHerdApi.Models;

namespace NerdHerdApi.Data.Configurations;

public class FieldCOnfiguration : IEntityTypeConfiguration<Field>
{
    public void Configure(EntityTypeBuilder<Field> builder)
    {
        builder.ToTable("fields");

        builder.Property(field => field.Name).UseCollation("case_insensitive");
        builder.HasIndex(field => field.Name).IsUnique();
        builder.Property(field => field.CreatedAt).HasDefaultValueSql("NOW()");
        builder.Property(field => field.UpdatedAt).HasDefaultValueSql("NOW()");
        builder.Property(field => field.Embedding).HasColumnType("vector(768)");
        builder
            .HasIndex(field => field.Embedding)
            .HasMethod("hnsw")
            .HasOperators("vector_cosine_ops");

        builder.Property(field => field.Id).HasColumnName("id");
        builder.Property(field => field.CreatedAt).HasColumnName("created_at");
        builder.Property(field => field.UpdatedAt).HasColumnName("updated_at");
        builder.Property(field => field.Name).HasColumnName("name");
        builder.Property(field => field.Embedding).HasColumnName("embedding");
        builder.Property(field => field.DomainId).HasColumnName("domain_id");

        builder.HasData([
            // 1. Computing, Data & AI
            new Field
            {
                Id = 1,
                DomainId = 1,
                Name = "Technology & Computing",
            },
            new Field
            {
                Id = 2,
                DomainId = 1,
                Name = "AI & Machine Learning",
            },
            new Field
            {
                Id = 3,
                DomainId = 1,
                Name = "Software Engineering",
            },
            new Field
            {
                Id = 4,
                DomainId = 1,
                Name = "System Design & Engineering",
            },
            new Field
            {
                Id = 5,
                DomainId = 1,
                Name = "Cybersecurity & Privacy",
            },
            new Field
            {
                Id = 6,
                DomainId = 1,
                Name = "Data Science & Analytics",
            },
            new Field
            {
                Id = 7,
                DomainId = 1,
                Name = "Space & Astronomy",
            },
            new Field
            {
                Id = 8,
                DomainId = 1,
                Name = "Engineering & Making",
            },
            // 2. Physical Sciences & Engineering
            new Field
            {
                Id = 9,
                DomainId = 2,
                Name = "Physics & Astronomy",
            },
            new Field
            {
                Id = 10,
                DomainId = 2,
                Name = "Chemistry & Materials Science",
            },
            new Field
            {
                Id = 11,
                DomainId = 2,
                Name = "Biological & Life Sciences",
            },
            new Field
            {
                Id = 12,
                DomainId = 2,
                Name = "Mechanical, Aerospace & Robotics",
            },
            new Field
            {
                Id = 13,
                DomainId = 2,
                Name = "Civil Engineering",
            },
            new Field
            {
                Id = 14,
                DomainId = 2,
                Name = "Construction Engineering",
            },
            new Field
            {
                Id = 15,
                DomainId = 2,
                Name = "Nuclear Engineering",
            },
            new Field
            {
                Id = 16,
                DomainId = 2,
                Name = "Biomedical Engineering",
            },
            // 3. Health, Medicine & Human Performance
            new Field
            {
                Id = 17,
                DomainId = 3,
                Name = "Clinical & Translational Medicine",
            },
            new Field
            {
                Id = 18,
                DomainId = 3,
                Name = "Cognitive Science & Neuroscience",
            },
            new Field
            {
                Id = 19,
                DomainId = 3,
                Name = "Human Factors & Ergonomics",
            },
            new Field
            {
                Id = 20,
                DomainId = 3,
                Name = "Pharmacology",
            },
            // 4. Mathematics & Logic
            new Field
            {
                Id = 21,
                DomainId = 4,
                Name = "Pure & Applied Mathematics",
            },
            new Field
            {
                Id = 22,
                DomainId = 4,
                Name = "Logic",
            },
            new Field
            {
                Id = 23,
                DomainId = 4,
                Name = "Mathematical Computation & Complexity",
            },
            new Field
            {
                Id = 24,
                DomainId = 4,
                Name = "Probability & Statistics",
            },
            // 5. Humanities, Philosophy & Culture
            new Field
            {
                Id = 25,
                DomainId = 5,
                Name = "Philosophy",
            },
            new Field
            {
                Id = 26,
                DomainId = 5,
                Name = "History & Historiography",
            },
            new Field
            {
                Id = 27,
                DomainId = 5,
                Name = "Literature & Rhetoric",
            },
            new Field
            {
                Id = 28,
                DomainId = 5,
                Name = "Ethics",
            },
            new Field
            {
                Id = 29,
                DomainId = 5,
                Name = "Linguistics",
            },
            new Field
            {
                Id = 30,
                DomainId = 5,
                Name = "Religion",
            },
            new Field
            {
                Id = 31,
                DomainId = 5,
                Name = "Myth & Worldviews",
            },
            // 6. Social Sciences, Economics & Governance
            new Field
            {
                Id = 32,
                DomainId = 6,
                Name = "Economics & Markets",
            },
            new Field
            {
                Id = 33,
                DomainId = 6,
                Name = "Sociology & Anthropology",
            },
            new Field
            {
                Id = 34,
                DomainId = 6,
                Name = "Political Science, Law & Policy",
            },
            new Field
            {
                Id = 35,
                DomainId = 6,
                Name = "Psychology & Behavioral Science",
            },
            // 7. Creative Arts & Design
            new Field
            {
                Id = 36,
                DomainId = 7,
                Name = "Visual & Fine Arts",
            },
            new Field
            {
                Id = 37,
                DomainId = 7,
                Name = "Music & Sound Arts",
            },
            new Field
            {
                Id = 38,
                DomainId = 7,
                Name = "Film Theater & Performing Arts",
            },
            new Field
            {
                Id = 39,
                DomainId = 7,
                Name = "Industrial, Spatial & Graphic Design",
            },
            new Field
            {
                Id = 40,
                DomainId = 7,
                Name = "Architecture",
            },
            // 8. Interdisciplinary
            new Field
            {
                Id = 41,
                DomainId = 8,
                Name = "Creative Coding & Generative Art",
            },
            new Field
            {
                Id = 42,
                DomainId = 8,
                Name = "XR, Games & Interactive Design",
            },
            new Field
            {
                Id = 43,
                DomainId = 8,
                Name = "Digital Humanities",
            },
            new Field
            {
                Id = 44,
                DomainId = 8,
                Name = "Computational Social Science",
            },
            new Field
            {
                Id = 45,
                DomainId = 8,
                Name = "Bio-Art & Design Fiction",
            },
            // 9. Education, Pedagogy & Knowledge Systems
            new Field
            {
                Id = 46,
                DomainId = 9,
                Name = "Learning Science & Pedagogy",
            },
            new Field
            {
                Id = 47,
                DomainId = 9,
                Name = "EdTech & Personal Knowledge Management",
            },
            new Field
            {
                Id = 48,
                DomainId = 9,
                Name = "Research Methods & Meta-Science",
            },
            // 10. Entrepreneurship, Craft & Practical Innovation
            new Field
            {
                Id = 49,
                DomainId = 10,
                Name = "Venture, Product & Strategy",
            },
            new Field
            {
                Id = 50,
                DomainId = 10,
                Name = "Maker Culture & Field Craft",
            },
            // 11. Sport & Exercise Sciences
            new Field
            {
                Id = 51,
                DomainId = 11,
                Name = "Exercise Physiology & Conditioning",
            },
            new Field
            {
                Id = 52,
                DomainId = 11,
                Name = "Biomechanics & Movement Analysis",
            },
            new Field
            {
                Id = 53,
                DomainId = 11,
                Name = "Sports Medicine, Recovery & Injury Prevention",
            },
            new Field
            {
                Id = 54,
                DomainId = 11,
                Name = "Sports Nutrition & Ergogenics",
            },
            new Field
            {
                Id = 55,
                DomainId = 11,
                Name = "Sport Psychology & Motor Learning",
            },
            new Field
            {
                Id = 56,
                DomainId = 11,
                Name = "Sports Analytics, Tech & Coaching",
            },
        ]);
    }
}
