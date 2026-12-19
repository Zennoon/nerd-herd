using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NerdHerdApi.Models;

namespace NerdHerdApi.Data.Configurations;

public class TopicConfiguration : IEntityTypeConfiguration<Topic>
{
    public void Configure(EntityTypeBuilder<Topic> builder)
    {
        builder.ToTable("topics");

        builder.Property(topic => topic.Name).UseCollation("case_insensitive");
        builder.HasIndex(topic => new { topic.Name, topic.FieldId }).IsUnique();
        builder.Property(topic => topic.CreatedAt).HasDefaultValueSql("NOW()");
        builder.Property(topic => topic.UpdatedAt).HasDefaultValueSql("NOW()");
        builder.Property(topic => topic.Embedding).HasColumnType("vector(768)");
        builder
            .HasIndex(topic => topic.Embedding)
            .HasMethod("hnsw")
            .HasOperators("vector_cosine_ops");

        builder.Property(topic => topic.Id).HasColumnName("id");
        builder.Property(topic => topic.CreatedAt).HasColumnName("created_at");
        builder.Property(topic => topic.UpdatedAt).HasColumnName("updated_at");
        builder.Property(topic => topic.Name).HasColumnName("name");
        builder.Property(topic => topic.Embedding).HasColumnName("embedding");
        builder.Property(topic => topic.FieldId).HasColumnName("field_id");

        builder.HasData([
            // 1. Technology & Computing (FieldId = 1)
            new Topic
            {
                Id = 1,
                FieldId = 1,
                Name = "Computing Basics & Digital Literacy",
            },
            new Topic
            {
                Id = 2,
                FieldId = 1,
                Name = "Hardware & Microprocessors",
            },
            new Topic
            {
                Id = 3,
                FieldId = 1,
                Name = "Operating Systems & Kernels",
            },
            new Topic
            {
                Id = 4,
                FieldId = 1,
                Name = "Networking & Protocols",
            },
            new Topic
            {
                Id = 5,
                FieldId = 1,
                Name = "Quantum Computing",
            },
            new Topic
            {
                Id = 6,
                FieldId = 1,
                Name = "Human-Computer Interaction",
            },
            new Topic
            {
                Id = 7,
                FieldId = 1,
                Name = "Open-Source Ecosystems",
            },
            new Topic
            {
                Id = 8,
                FieldId = 1,
                Name = "Cross-Disciplinary & Wildcard",
            },
            new Topic
            {
                Id = 9,
                FieldId = 1,
                Name = "Tech Memes & Humor",
            },
            // 2. AI & Machine Learning (FieldId = 2)
            new Topic
            {
                Id = 10,
                FieldId = 2,
                Name = "ML Fundamentals & Intuition",
            },
            new Topic
            {
                Id = 11,
                FieldId = 2,
                Name = "Reinforcement Learning",
            },
            new Topic
            {
                Id = 12,
                FieldId = 2,
                Name = "Neural Networks & Deep Learning",
            },
            new Topic
            {
                Id = 13,
                FieldId = 2,
                Name = "Foundation Models & LLMs",
            },
            new Topic
            {
                Id = 14,
                FieldId = 2,
                Name = "Computer Vision",
            },
            new Topic
            {
                Id = 15,
                FieldId = 2,
                Name = "Natural Language Processing",
            },
            new Topic
            {
                Id = 16,
                FieldId = 2,
                Name = "AI Alignment & Safety",
            },
            new Topic
            {
                Id = 17,
                FieldId = 2,
                Name = "Edge AI & TinyML",
            },
            new Topic
            {
                Id = 18,
                FieldId = 2,
                Name = "Cross-Disciplinary & Wildcard",
            },
            new Topic
            {
                Id = 19,
                FieldId = 2,
                Name = "AI & ML Memes & Humor",
            },
            // 3. Software Engineering (FieldId = 3)
            new Topic
            {
                Id = 20,
                FieldId = 3,
                Name = "Programming Basics & First Steps",
            },
            new Topic
            {
                Id = 21,
                FieldId = 3,
                Name = "Compilers & Runtimes",
            },
            new Topic
            {
                Id = 22,
                FieldId = 3,
                Name = "API Design & Protocols",
            },
            new Topic
            {
                Id = 23,
                FieldId = 3,
                Name = "Testing & Formal Verification",
            },
            new Topic
            {
                Id = 24,
                FieldId = 3,
                Name = "Developer Experience & Tooling",
            },
            new Topic
            {
                Id = 25,
                FieldId = 3,
                Name = "Clean Architecture & Patterns",
            },
            new Topic
            {
                Id = 26,
                FieldId = 3,
                Name = "Web & Mobile Engineering",
            },
            new Topic
            {
                Id = 27,
                FieldId = 3,
                Name = "Cross-Disciplinary & Wildcard",
            },
            new Topic
            {
                Id = 28,
                FieldId = 3,
                Name = "Dev Memes & Humor",
            },
            // 4. System Design & Engineering (FieldId = 4)
            new Topic
            {
                Id = 29,
                FieldId = 4,
                Name = "Client-Server & Scaling Basics",
            },
            new Topic
            {
                Id = 30,
                FieldId = 4,
                Name = "Distributed Systems",
            },
            new Topic
            {
                Id = 31,
                FieldId = 4,
                Name = "High Availability & Fault Tolerance",
            },
            new Topic
            {
                Id = 32,
                FieldId = 4,
                Name = "Database Internals & Storage",
            },
            new Topic
            {
                Id = 33,
                FieldId = 4,
                Name = "Event-Driven Architecture",
            },
            new Topic
            {
                Id = 34,
                FieldId = 4,
                Name = "DevOps, CI/CD & Observability",
            },
            new Topic
            {
                Id = 35,
                FieldId = 4,
                Name = "Cloud & Edge Infrastructure",
            },
            new Topic
            {
                Id = 36,
                FieldId = 4,
                Name = "Cross-Disciplinary & Wildcard",
            },
            new Topic
            {
                Id = 37,
                FieldId = 4,
                Name = "Systems & Outage Memes",
            },
            // 5. Cybersecurity & Privacy (FieldId = 5)
            new Topic
            {
                Id = 38,
                FieldId = 5,
                Name = "Everyday Digital Safety & Hygiene",
            },
            new Topic
            {
                Id = 39,
                FieldId = 5,
                Name = "Applied Cryptography",
            },
            new Topic
            {
                Id = 40,
                FieldId = 5,
                Name = "Threat Modeling & AppSec",
            },
            new Topic
            {
                Id = 41,
                FieldId = 5,
                Name = "Zero-Trust Architecture",
            },
            new Topic
            {
                Id = 42,
                FieldId = 5,
                Name = "Reverse Engineering & Malware Analysis",
            },
            new Topic
            {
                Id = 43,
                FieldId = 5,
                Name = "Differential Privacy & Anonymity",
            },
            new Topic
            {
                Id = 44,
                FieldId = 5,
                Name = "Hardware & Firmware Security",
            },
            new Topic
            {
                Id = 45,
                FieldId = 5,
                Name = "Cross-Disciplinary & Wildcard",
            },
            new Topic
            {
                Id = 46,
                FieldId = 5,
                Name = "Security Memes & Humor",
            },
            // 6. Data Science & Analytics (FieldId = 6)
            new Topic
            {
                Id = 47,
                FieldId = 6,
                Name = "Spreadsheets, Charts & Data Literacy",
            },
            new Topic
            {
                Id = 48,
                FieldId = 6,
                Name = "Causal Inference",
            },
            new Topic
            {
                Id = 49,
                FieldId = 6,
                Name = "Time-Series Forecasting",
            },
            new Topic
            {
                Id = 50,
                FieldId = 6,
                Name = "Data Visualization & Storytelling",
            },
            new Topic
            {
                Id = 51,
                FieldId = 6,
                Name = "Data Engineering & Pipelines",
            },
            new Topic
            {
                Id = 52,
                FieldId = 6,
                Name = "Information Retrieval & Search",
            },
            new Topic
            {
                Id = 53,
                FieldId = 6,
                Name = "Geospatial Analytics",
            },
            new Topic
            {
                Id = 54,
                FieldId = 6,
                Name = "Cross-Disciplinary & Wildcard",
            },
            new Topic
            {
                Id = 55,
                FieldId = 6,
                Name = "Data Memes & Humor",
            },
            // 7. Space & Astronomy (FieldId = 7)
            new Topic
            {
                Id = 56,
                FieldId = 7,
                Name = "Stargazing & Solar System Basics",
            },
            new Topic
            {
                Id = 57,
                FieldId = 7,
                Name = "Orbital Mechanics & Astrodynamics",
            },
            new Topic
            {
                Id = 58,
                FieldId = 7,
                Name = "Spacecraft & Satellite Engineering",
            },
            new Topic
            {
                Id = 59,
                FieldId = 7,
                Name = "Exoplanets & Astrobiology",
            },
            new Topic
            {
                Id = 60,
                FieldId = 7,
                Name = "Observational Astronomy",
            },
            new Topic
            {
                Id = 61,
                FieldId = 7,
                Name = "Space Exploration & Habitation",
            },
            new Topic
            {
                Id = 62,
                FieldId = 7,
                Name = "Cross-Disciplinary & Wildcard",
            },
            new Topic
            {
                Id = 63,
                FieldId = 7,
                Name = "Space & Astronomy Memes",
            },
            // 8. Engineering & Making (FieldId = 8)
            new Topic
            {
                Id = 64,
                FieldId = 8,
                Name = "Basic Circuits & Starter Kits",
            },
            new Topic
            {
                Id = 65,
                FieldId = 8,
                Name = "Embedded Systems & Microcontrollers",
            },
            new Topic
            {
                Id = 66,
                FieldId = 8,
                Name = "PCB Design & Electronics",
            },
            new Topic
            {
                Id = 67,
                FieldId = 8,
                Name = "3D Printing & Rapid Prototyping",
            },
            new Topic
            {
                Id = 68,
                FieldId = 8,
                Name = "CNC & Digital Fabrication",
            },
            new Topic
            {
                Id = 69,
                FieldId = 8,
                Name = "Open-Source Hardware",
            },
            new Topic
            {
                Id = 70,
                FieldId = 8,
                Name = "Cross-Disciplinary & Wildcard",
            },
            new Topic
            {
                Id = 71,
                FieldId = 8,
                Name = "Maker & Hardware Memes",
            },
            // 9. Physics & Astronomy (FieldId = 9)
            new Topic
            {
                Id = 72,
                FieldId = 9,
                Name = "Newtonian Mechanics & Everyday Physics",
            },
            new Topic
            {
                Id = 73,
                FieldId = 9,
                Name = "Quantum Mechanics & Field Theory",
            },
            new Topic
            {
                Id = 74,
                FieldId = 9,
                Name = "Astrophysics & Cosmology",
            },
            new Topic
            {
                Id = 75,
                FieldId = 9,
                Name = "Condensed Matter Physics",
            },
            new Topic
            {
                Id = 76,
                FieldId = 9,
                Name = "Optics, Lasers & Photonics",
            },
            new Topic
            {
                Id = 77,
                FieldId = 9,
                Name = "Particle & High-Energy Physics",
            },
            new Topic
            {
                Id = 78,
                FieldId = 9,
                Name = "Fluid Dynamics & Thermodynamics",
            },
            new Topic
            {
                Id = 79,
                FieldId = 9,
                Name = "Cross-Disciplinary & Wildcard",
            },
            new Topic
            {
                Id = 80,
                FieldId = 9,
                Name = "Physics Memes & Humor",
            },
            // 10. Chemistry & Materials Science (FieldId = 10)
            new Topic
            {
                Id = 81,
                FieldId = 10,
                Name = "Everyday Chemistry & Periodic Basics",
            },
            new Topic
            {
                Id = 82,
                FieldId = 10,
                Name = "Polymers & Soft Matter",
            },
            new Topic
            {
                Id = 83,
                FieldId = 10,
                Name = "Nanomaterials & Metamaterials",
            },
            new Topic
            {
                Id = 84,
                FieldId = 10,
                Name = "Electrochemistry & Battery Tech",
            },
            new Topic
            {
                Id = 85,
                FieldId = 10,
                Name = "Catalysis & Green Chemistry",
            },
            new Topic
            {
                Id = 86,
                FieldId = 10,
                Name = "Organic & Medicinal Synthesis",
            },
            new Topic
            {
                Id = 87,
                FieldId = 10,
                Name = "Computational Chemistry",
            },
            new Topic
            {
                Id = 88,
                FieldId = 10,
                Name = "Cross-Disciplinary & Wildcard",
            },
            new Topic
            {
                Id = 89,
                FieldId = 10,
                Name = "Chem & Materials Memes",
            },
            // 11. Biological & Life Sciences (FieldId = 11)
            new Topic
            {
                Id = 90,
                FieldId = 11,
                Name = "Cell Biology & Natural History Basics",
            },
            new Topic
            {
                Id = 91,
                FieldId = 11,
                Name = "Synthetic Biology",
            },
            new Topic
            {
                Id = 92,
                FieldId = 11,
                Name = "Genomics & Epigenetics",
            },
            new Topic
            {
                Id = 93,
                FieldId = 11,
                Name = "Computational Biology & Bioinformatics",
            },
            new Topic
            {
                Id = 94,
                FieldId = 11,
                Name = "Microbiology & Microbiomes",
            },
            new Topic
            {
                Id = 95,
                FieldId = 11,
                Name = "Ecology & Conservation Biology",
            },
            new Topic
            {
                Id = 96,
                FieldId = 11,
                Name = "Evolutionary Biology",
            },
            new Topic
            {
                Id = 97,
                FieldId = 11,
                Name = "Cross-Disciplinary & Wildcard",
            },
            new Topic
            {
                Id = 98,
                FieldId = 11,
                Name = "Bio & Lab Memes",
            },
            // 12. Mechanical, Aerospace & Robotics (FieldId = 12)
            new Topic
            {
                Id = 99,
                FieldId = 12,
                Name = "Simple Machines & Flight Basics",
            },
            new Topic
            {
                Id = 100,
                FieldId = 12,
                Name = "Autonomous Systems & SLAM",
            },
            new Topic
            {
                Id = 101,
                FieldId = 12,
                Name = "Propulsion & Aerodynamics",
            },
            new Topic
            {
                Id = 102,
                FieldId = 12,
                Name = "Mechatronics & Actuators",
            },
            new Topic
            {
                Id = 103,
                FieldId = 12,
                Name = "Soft & Bio-Inspired Robotics",
            },
            new Topic
            {
                Id = 104,
                FieldId = 12,
                Name = "Control Theory & Dynamics",
            },
            new Topic
            {
                Id = 105,
                FieldId = 12,
                Name = "CAD, FEA & Simulation",
            },
            new Topic
            {
                Id = 106,
                FieldId = 12,
                Name = "Cross-Disciplinary & Wildcard",
            },
            new Topic
            {
                Id = 107,
                FieldId = 12,
                Name = "Robotics & MechE Memes",
            },
            // 13. Civil Engineering (FieldId = 13)
            new Topic
            {
                Id = 108,
                FieldId = 13,
                Name = "Structures, Bridges & Infrastructure Basics",
            },
            new Topic
            {
                Id = 109,
                FieldId = 13,
                Name = "Structural Analysis & Seismic Design",
            },
            new Topic
            {
                Id = 110,
                FieldId = 13,
                Name = "Geotechnical & Foundation Engineering",
            },
            new Topic
            {
                Id = 111,
                FieldId = 13,
                Name = "Transportation & Transit Systems",
            },
            new Topic
            {
                Id = 112,
                FieldId = 13,
                Name = "Water Resources & Hydrology",
            },
            new Topic
            {
                Id = 113,
                FieldId = 13,
                Name = "Environmental & Sanitation Engineering",
            },
            new Topic
            {
                Id = 114,
                FieldId = 13,
                Name = "Cross-Disciplinary & Wildcard",
            },
            new Topic
            {
                Id = 115,
                FieldId = 13,
                Name = "Civil Engineering Memes",
            },
            // 14. Construction Engineering (FieldId = 14)
            new Topic
            {
                Id = 116,
                FieldId = 14,
                Name = "Building Information Modeling (BIM)",
            },
            new Topic
            {
                Id = 117,
                FieldId = 14,
                Name = "Sustainable & Green Building Materials",
            },
            new Topic
            {
                Id = 118,
                FieldId = 14,
                Name = "Modular & Prefabricated Construction",
            },
            new Topic
            {
                Id = 119,
                FieldId = 14,
                Name = "Construction Automation & Site Tech",
            },
            new Topic
            {
                Id = 120,
                FieldId = 14,
                Name = "Project Scheduling & Cost Estimation",
            },
            new Topic
            {
                Id = 121,
                FieldId = 14,
                Name = "Cross-Disciplinary & Wildcard",
            },
            new Topic
            {
                Id = 122,
                FieldId = 14,
                Name = "Construction & Site Memes",
            },
            // 15. Nuclear Engineering (FieldId = 15)
            new Topic
            {
                Id = 123,
                FieldId = 15,
                Name = "How Atoms & Reactors Work (Basics)",
            },
            new Topic
            {
                Id = 124,
                FieldId = 15,
                Name = "Fission Reactor Design & SMRs",
            },
            new Topic
            {
                Id = 125,
                FieldId = 15,
                Name = "Nuclear Fusion & Plasma Physics",
            },
            new Topic
            {
                Id = 126,
                FieldId = 15,
                Name = "Radiation Protection & Shielding",
            },
            new Topic
            {
                Id = 127,
                FieldId = 15,
                Name = "Nuclear Fuel Cycles & Waste Management",
            },
            new Topic
            {
                Id = 128,
                FieldId = 15,
                Name = "Medical Isotopes & Radiotherapy",
            },
            new Topic
            {
                Id = 129,
                FieldId = 15,
                Name = "Cross-Disciplinary & Wildcard",
            },
            new Topic
            {
                Id = 130,
                FieldId = 15,
                Name = "Nuclear & Reactor Memes",
            },
            // 16. Biomedical Engineering (FieldId = 16)
            new Topic
            {
                Id = 131,
                FieldId = 16,
                Name = "Medical Imaging & Instrumentation",
            },
            new Topic
            {
                Id = 132,
                FieldId = 16,
                Name = "Biomaterials & Tissue Engineering",
            },
            new Topic
            {
                Id = 133,
                FieldId = 16,
                Name = "Prosthetics & Neural Interfaces",
            },
            new Topic
            {
                Id = 134,
                FieldId = 16,
                Name = "Biosensors & Lab-on-a-Chip",
            },
            new Topic
            {
                Id = 135,
                FieldId = 16,
                Name = "Biomedical Signal Processing",
            },
            new Topic
            {
                Id = 136,
                FieldId = 16,
                Name = "Cross-Disciplinary & Wildcard",
            },
            new Topic
            {
                Id = 137,
                FieldId = 16,
                Name = "BioMed Memes & Humor",
            },
            // 17. Clinical & Translational Medicine (FieldId = 17)
            new Topic
            {
                Id = 138,
                FieldId = 17,
                Name = "Human Body & Health Literacy Basics",
            },
            new Topic
            {
                Id = 139,
                FieldId = 17,
                Name = "Precision & Genomic Medicine",
            },
            new Topic
            {
                Id = 140,
                FieldId = 17,
                Name = "Diagnostics & Pathology",
            },
            new Topic
            {
                Id = 141,
                FieldId = 17,
                Name = "Immunology & Vaccinology",
            },
            new Topic
            {
                Id = 142,
                FieldId = 17,
                Name = "Infectious Disease & Epidemiology",
            },
            new Topic
            {
                Id = 143,
                FieldId = 17,
                Name = "Clinical Trials & Evidence-Based Medicine",
            },
            new Topic
            {
                Id = 144,
                FieldId = 17,
                Name = "Global & Public Health",
            },
            new Topic
            {
                Id = 145,
                FieldId = 17,
                Name = "Cross-Disciplinary & Wildcard",
            },
            new Topic
            {
                Id = 146,
                FieldId = 17,
                Name = "Med & Clinical Memes",
            },
            // 18. Cognitive Science & Neuroscience (FieldId = 18)
            new Topic
            {
                Id = 147,
                FieldId = 18,
                Name = "How the Brain Works (Intro & Basics)",
            },
            new Topic
            {
                Id = 148,
                FieldId = 18,
                Name = "Perception & Attention",
            },
            new Topic
            {
                Id = 149,
                FieldId = 18,
                Name = "Memory & Neuroplasticity",
            },
            new Topic
            {
                Id = 150,
                FieldId = 18,
                Name = "Computational Neuroscience",
            },
            new Topic
            {
                Id = 151,
                FieldId = 18,
                Name = "Decision-Making & Cognitive Biases",
            },
            new Topic
            {
                Id = 152,
                FieldId = 18,
                Name = "Consciousness Studies",
            },
            new Topic
            {
                Id = 153,
                FieldId = 18,
                Name = "Neuroimaging & Electrophysiology",
            },
            new Topic
            {
                Id = 154,
                FieldId = 18,
                Name = "Cross-Disciplinary & Wildcard",
            },
            new Topic
            {
                Id = 155,
                FieldId = 18,
                Name = "Neuro & CogSci Memes",
            },
            // 19. Human Factors & Ergonomics (FieldId = 19)
            new Topic
            {
                Id = 156,
                FieldId = 19,
                Name = "Cognitive Load & Interface Design",
            },
            new Topic
            {
                Id = 157,
                FieldId = 19,
                Name = "Assistive & Accessible Technology",
            },
            new Topic
            {
                Id = 158,
                FieldId = 19,
                Name = "Wearables & Biometric Monitoring",
            },
            new Topic
            {
                Id = 159,
                FieldId = 19,
                Name = "Physical Ergonomics & Workplace Design",
            },
            new Topic
            {
                Id = 160,
                FieldId = 19,
                Name = "Safety Engineering & Human Error",
            },
            new Topic
            {
                Id = 161,
                FieldId = 19,
                Name = "Cross-Disciplinary & Wildcard",
            },
            new Topic
            {
                Id = 162,
                FieldId = 19,
                Name = "Ergonomics & UX Memes",
            },
            // 20. Pharmacology (FieldId = 20)
            new Topic
            {
                Id = 163,
                FieldId = 20,
                Name = "How Medicines Work (Basics)",
            },
            new Topic
            {
                Id = 164,
                FieldId = 20,
                Name = "Pharmacokinetics & Pharmacodynamics",
            },
            new Topic
            {
                Id = 165,
                FieldId = 20,
                Name = "Drug Discovery & Molecular Docking",
            },
            new Topic
            {
                Id = 166,
                FieldId = 20,
                Name = "Neuropharmacology & Psychotropics",
            },
            new Topic
            {
                Id = 167,
                FieldId = 20,
                Name = "Toxicology & Adverse Drug Reactions",
            },
            new Topic
            {
                Id = 168,
                FieldId = 20,
                Name = "Targeted Drug Delivery Systems",
            },
            new Topic
            {
                Id = 169,
                FieldId = 20,
                Name = "Cross-Disciplinary & Wildcard",
            },
            new Topic
            {
                Id = 170,
                FieldId = 20,
                Name = "Pharmacology Memes & Humor",
            },
            // 21. Pure & Applied Mathematics (FieldId = 21)
            new Topic
            {
                Id = 171,
                FieldId = 21,
                Name = "Arithmetic, Algebra & Geometry Basics",
            },
            new Topic
            {
                Id = 172,
                FieldId = 21,
                Name = "Topology & Differential Geometry",
            },
            new Topic
            {
                Id = 173,
                FieldId = 21,
                Name = "Abstract Algebra & Number Theory",
            },
            new Topic
            {
                Id = 174,
                FieldId = 21,
                Name = "Graph Theory & Combinatorics",
            },
            new Topic
            {
                Id = 175,
                FieldId = 21,
                Name = "Linear Algebra & Optimization",
            },
            new Topic
            {
                Id = 176,
                FieldId = 21,
                Name = "Differential Equations & Dynamical Systems",
            },
            new Topic
            {
                Id = 177,
                FieldId = 21,
                Name = "Category Theory",
            },
            new Topic
            {
                Id = 178,
                FieldId = 21,
                Name = "Cross-Disciplinary & Wildcard",
            },
            new Topic
            {
                Id = 179,
                FieldId = 21,
                Name = "Math Memes & Humor",
            },
            // 22. Logic (FieldId = 22)
            new Topic
            {
                Id = 180,
                FieldId = 22,
                Name = "Everyday Reasoning & Deductive Basics",
            },
            new Topic
            {
                Id = 181,
                FieldId = 22,
                Name = "Formal & Symbolic Logic",
            },
            new Topic
            {
                Id = 182,
                FieldId = 22,
                Name = "Modal & Temporal Logic",
            },
            new Topic
            {
                Id = 183,
                FieldId = 22,
                Name = "Set Theory & Foundations of Math",
            },
            new Topic
            {
                Id = 184,
                FieldId = 22,
                Name = "Type Theory & Proof Assistants",
            },
            new Topic
            {
                Id = 185,
                FieldId = 22,
                Name = "Model Theory & Proof Theory",
            },
            new Topic
            {
                Id = 186,
                FieldId = 22,
                Name = "Cross-Disciplinary & Wildcard",
            },
            new Topic
            {
                Id = 187,
                FieldId = 22,
                Name = "Logic Memes & Paradoxes",
            },
            // 23. Mathematical Computation & Complexity (FieldId = 23)
            new Topic
            {
                Id = 188,
                FieldId = 23,
                Name = "Algorithms & Problem-Solving Basics",
            },
            new Topic
            {
                Id = 189,
                FieldId = 23,
                Name = "Computability & Automata Theory",
            },
            new Topic
            {
                Id = 190,
                FieldId = 23,
                Name = "Computational Complexity Classes",
            },
            new Topic
            {
                Id = 191,
                FieldId = 23,
                Name = "Algorithmic Game Theory",
            },
            new Topic
            {
                Id = 192,
                FieldId = 23,
                Name = "Information Theory & Coding",
            },
            new Topic
            {
                Id = 193,
                FieldId = 23,
                Name = "Numerical Analysis & Scientific Computing",
            },
            new Topic
            {
                Id = 194,
                FieldId = 23,
                Name = "Cross-Disciplinary & Wildcard",
            },
            new Topic
            {
                Id = 195,
                FieldId = 23,
                Name = "Complexity & Algo Memes",
            },
            // 24. Probability & Statistics (FieldId = 24)
            new Topic
            {
                Id = 196,
                FieldId = 24,
                Name = "Chance, Averages & Everyday Stats",
            },
            new Topic
            {
                Id = 197,
                FieldId = 24,
                Name = "Bayesian Inference",
            },
            new Topic
            {
                Id = 198,
                FieldId = 24,
                Name = "Stochastic Processes & Markov Chains",
            },
            new Topic
            {
                Id = 199,
                FieldId = 24,
                Name = "Experimental Design & Hypothesis Testing",
            },
            new Topic
            {
                Id = 200,
                FieldId = 24,
                Name = "Multivariate & Nonparametric Statistics",
            },
            new Topic
            {
                Id = 201,
                FieldId = 24,
                Name = "Monte Carlo Methods",
            },
            new Topic
            {
                Id = 202,
                FieldId = 24,
                Name = "Cross-Disciplinary & Wildcard",
            },
            new Topic
            {
                Id = 203,
                FieldId = 24,
                Name = "Stats & P-Value Memes",
            },
            // 25. Philosophy (FieldId = 25)
            new Topic
            {
                Id = 204,
                FieldId = 25,
                Name = "Intro to Philosophy & Big Questions",
            },
            new Topic
            {
                Id = 205,
                FieldId = 25,
                Name = "Epistemology",
            },
            new Topic
            {
                Id = 206,
                FieldId = 25,
                Name = "Philosophy of Science & Tech",
            },
            new Topic
            {
                Id = 207,
                FieldId = 25,
                Name = "Metaphysics & Ontology",
            },
            new Topic
            {
                Id = 208,
                FieldId = 25,
                Name = "Philosophy of Mind",
            },
            new Topic
            {
                Id = 209,
                FieldId = 25,
                Name = "Aesthetics",
            },
            new Topic
            {
                Id = 210,
                FieldId = 25,
                Name = "Political & Social Philosophy",
            },
            new Topic
            {
                Id = 211,
                FieldId = 25,
                Name = "Cross-Disciplinary & Wildcard",
            },
            new Topic
            {
                Id = 212,
                FieldId = 25,
                Name = "Philosophy Memes & Humor",
            },
            // 26. History & Historiography (FieldId = 26)
            new Topic
            {
                Id = 213,
                FieldId = 26,
                Name = "History of Science & Technology",
            },
            new Topic
            {
                Id = 214,
                FieldId = 26,
                Name = "Intellectual & Cultural History",
            },
            new Topic
            {
                Id = 215,
                FieldId = 26,
                Name = "Archival & Historiographical Methods",
            },
            new Topic
            {
                Id = 216,
                FieldId = 26,
                Name = "Oral History & Memory",
            },
            new Topic
            {
                Id = 217,
                FieldId = 26,
                Name = "Global & Comparative History",
            },
            new Topic
            {
                Id = 218,
                FieldId = 26,
                Name = "Cross-Disciplinary & Wildcard",
            },
            new Topic
            {
                Id = 219,
                FieldId = 26,
                Name = "History Memes & Humor",
            },
            // 27. Literature & Rhetoric (FieldId = 27)
            new Topic
            {
                Id = 220,
                FieldId = 27,
                Name = "Reading, Storytelling & Writing Basics",
            },
            new Topic
            {
                Id = 221,
                FieldId = 27,
                Name = "Comparative Literature",
            },
            new Topic
            {
                Id = 222,
                FieldId = 27,
                Name = "Narratology & Poetics",
            },
            new Topic
            {
                Id = 223,
                FieldId = 27,
                Name = "Rhetoric & Argumentation",
            },
            new Topic
            {
                Id = 224,
                FieldId = 27,
                Name = "Speculative & Sci-Fi Literature",
            },
            new Topic
            {
                Id = 225,
                FieldId = 27,
                Name = "Technical & Scientific Writing",
            },
            new Topic
            {
                Id = 226,
                FieldId = 27,
                Name = "Cross-Disciplinary & Wildcard",
            },
            new Topic
            {
                Id = 227,
                FieldId = 27,
                Name = "Literary & Book Memes",
            },
            // 28. Ethics (FieldId = 28)
            new Topic
            {
                Id = 228,
                FieldId = 28,
                Name = "Everyday Moral Dilemmas & Basics",
            },
            new Topic
            {
                Id = 229,
                FieldId = 28,
                Name = "AI & Algorithmic Ethics",
            },
            new Topic
            {
                Id = 230,
                FieldId = 28,
                Name = "Bioethics & Medical Ethics",
            },
            new Topic
            {
                Id = 231,
                FieldId = 28,
                Name = "Environmental & Climate Ethics",
            },
            new Topic
            {
                Id = 232,
                FieldId = 28,
                Name = "Normative Ethics & Metaethics",
            },
            new Topic
            {
                Id = 233,
                FieldId = 28,
                Name = "Research Integrity & Academic Ethics",
            },
            new Topic
            {
                Id = 234,
                FieldId = 28,
                Name = "Cross-Disciplinary & Wildcard",
            },
            new Topic
            {
                Id = 235,
                FieldId = 28,
                Name = "Ethics Dilemmas & Humor",
            },
            // 29. Linguistics (FieldId = 29)
            new Topic
            {
                Id = 236,
                FieldId = 29,
                Name = "How Languages Work (Intro & Basics)",
            },
            new Topic
            {
                Id = 237,
                FieldId = 29,
                Name = "Syntax, Semantics & Pragmatics",
            },
            new Topic
            {
                Id = 238,
                FieldId = 29,
                Name = "Phonetics & Phonology",
            },
            new Topic
            {
                Id = 239,
                FieldId = 29,
                Name = "Sociolinguistics & Dialectology",
            },
            new Topic
            {
                Id = 240,
                FieldId = 29,
                Name = "Historical & Comparative Linguistics",
            },
            new Topic
            {
                Id = 241,
                FieldId = 29,
                Name = "Psycholinguistics & Language Acquisition",
            },
            new Topic
            {
                Id = 242,
                FieldId = 29,
                Name = "Translation & Localization Studies",
            },
            new Topic
            {
                Id = 243,
                FieldId = 29,
                Name = "Cross-Disciplinary & Wildcard",
            },
            new Topic
            {
                Id = 244,
                FieldId = 29,
                Name = "Linguistics & Wordplay Memes",
            },
            // 30. Religion (FieldId = 30)
            new Topic
            {
                Id = 245,
                FieldId = 30,
                Name = "Comparative Religion",
            },
            new Topic
            {
                Id = 246,
                FieldId = 30,
                Name = "Sacred Texts & Hermeneutics",
            },
            new Topic
            {
                Id = 247,
                FieldId = 30,
                Name = "Theology & Philosophical Traditions",
            },
            new Topic
            {
                Id = 248,
                FieldId = 30,
                Name = "Sociology & Anthropology of Religion",
            },
            new Topic
            {
                Id = 249,
                FieldId = 30,
                Name = "Ritual, Liturgy & Mysticism",
            },
            new Topic
            {
                Id = 250,
                FieldId = 30,
                Name = "Cross-Disciplinary & Wildcard",
            },
            new Topic
            {
                Id = 251,
                FieldId = 30,
                Name = "Religion & Theology Humor",
            },
            // 31. Myth & Worldviews (FieldId = 31)
            new Topic
            {
                Id = 252,
                FieldId = 31,
                Name = "Comparative Mythology & Folklore",
            },
            new Topic
            {
                Id = 253,
                FieldId = 31,
                Name = "Symbolism & Archetypes",
            },
            new Topic
            {
                Id = 254,
                FieldId = 31,
                Name = "Cosmologies & Origin Narratives",
            },
            new Topic
            {
                Id = 255,
                FieldId = 31,
                Name = "Indigenous Knowledge & Worldviews",
            },
            new Topic
            {
                Id = 256,
                FieldId = 31,
                Name = "Secularism & Modern Mythmaking",
            },
            new Topic
            {
                Id = 257,
                FieldId = 31,
                Name = "Cross-Disciplinary & Wildcard",
            },
            new Topic
            {
                Id = 258,
                FieldId = 31,
                Name = "Mythology & Lore Memes",
            },
            // 32. Economics & Markets (FieldId = 32)
            new Topic
            {
                Id = 259,
                FieldId = 32,
                Name = "Personal Finance & Econ Basics",
            },
            new Topic
            {
                Id = 260,
                FieldId = 32,
                Name = "Behavioral Economics",
            },
            new Topic
            {
                Id = 261,
                FieldId = 32,
                Name = "Mechanism & Market Design",
            },
            new Topic
            {
                Id = 262,
                FieldId = 32,
                Name = "Macroeconomics & Monetary Policy",
            },
            new Topic
            {
                Id = 263,
                FieldId = 32,
                Name = "Development & Emerging Markets",
            },
            new Topic
            {
                Id = 264,
                FieldId = 32,
                Name = "Econometrics",
            },
            new Topic
            {
                Id = 265,
                FieldId = 32,
                Name = "Economics of Innovation & Labor",
            },
            new Topic
            {
                Id = 266,
                FieldId = 32,
                Name = "Cross-Disciplinary & Wildcard",
            },
            new Topic
            {
                Id = 267,
                FieldId = 32,
                Name = "Econ Memes & Humor",
            },
            // 33. Sociology & Anthropology (FieldId = 33)
            new Topic
            {
                Id = 268,
                FieldId = 33,
                Name = "Society & Culture Basics",
            },
            new Topic
            {
                Id = 269,
                FieldId = 33,
                Name = "Science & Technology Studies (STS)",
            },
            new Topic
            {
                Id = 270,
                FieldId = 33,
                Name = "Ethnography & Fieldwork",
            },
            new Topic
            {
                Id = 271,
                FieldId = 33,
                Name = "Social Networks & Institutions",
            },
            new Topic
            {
                Id = 272,
                FieldId = 33,
                Name = "Urban & Digital Anthropology",
            },
            new Topic
            {
                Id = 273,
                FieldId = 33,
                Name = "Cultural Evolution & Subcultures",
            },
            new Topic
            {
                Id = 274,
                FieldId = 33,
                Name = "Cross-Disciplinary & Wildcard",
            },
            new Topic
            {
                Id = 275,
                FieldId = 33,
                Name = "Sociology & Anthro Memes",
            },
            // 34. Political Science, Law & Policy (FieldId = 34)
            new Topic
            {
                Id = 276,
                FieldId = 34,
                Name = "Civics, Law & Policy Basics",
            },
            new Topic
            {
                Id = 277,
                FieldId = 34,
                Name = "Tech Regulation & AI Governance",
            },
            new Topic
            {
                Id = 278,
                FieldId = 34,
                Name = "Intellectual Property & Open Commons",
            },
            new Topic
            {
                Id = 279,
                FieldId = 34,
                Name = "Institutional & Constitutional Design",
            },
            new Topic
            {
                Id = 280,
                FieldId = 34,
                Name = "International Relations & Geopolitics",
            },
            new Topic
            {
                Id = 281,
                FieldId = 34,
                Name = "Public Policy Analysis",
            },
            new Topic
            {
                Id = 282,
                FieldId = 34,
                Name = "Cross-Disciplinary & Wildcard",
            },
            new Topic
            {
                Id = 283,
                FieldId = 34,
                Name = "Law, Policy & PolSci Memes",
            },
            // 35. Psychology & Behavioral Science (FieldId = 35)
            new Topic
            {
                Id = 284,
                FieldId = 35,
                Name = "Everyday Psychology & Mind Basics",
            },
            new Topic
            {
                Id = 285,
                FieldId = 35,
                Name = "Social & Group Psychology",
            },
            new Topic
            {
                Id = 286,
                FieldId = 35,
                Name = "Developmental Psychology",
            },
            new Topic
            {
                Id = 287,
                FieldId = 35,
                Name = "Motivation, Habits & Behavior Change",
            },
            new Topic
            {
                Id = 288,
                FieldId = 35,
                Name = "Psychometrics & Personality",
            },
            new Topic
            {
                Id = 289,
                FieldId = 35,
                Name = "Clinical & Health Psychology",
            },
            new Topic
            {
                Id = 290,
                FieldId = 35,
                Name = "Cross-Disciplinary & Wildcard",
            },
            new Topic
            {
                Id = 291,
                FieldId = 35,
                Name = "Psych Memes & Humor",
            },
            // 36. Visual & Fine Arts (FieldId = 36)
            new Topic
            {
                Id = 292,
                FieldId = 36,
                Name = "Drawing & Art Basics for Beginners",
            },
            new Topic
            {
                Id = 293,
                FieldId = 36,
                Name = "Painting, Drawing & Printmaking",
            },
            new Topic
            {
                Id = 294,
                FieldId = 36,
                Name = "Sculpture & Spatial Installation",
            },
            new Topic
            {
                Id = 295,
                FieldId = 36,
                Name = "Color Theory & Composition",
            },
            new Topic
            {
                Id = 296,
                FieldId = 36,
                Name = "Photography & Visual Storytelling",
            },
            new Topic
            {
                Id = 297,
                FieldId = 36,
                Name = "Art History, Criticism & Curation",
            },
            new Topic
            {
                Id = 298,
                FieldId = 36,
                Name = "Cross-Disciplinary & Wildcard",
            },
            new Topic
            {
                Id = 299,
                FieldId = 36,
                Name = "Art Memes & Humor",
            },
            // 37. Music & Sound Arts (FieldId = 37)
            new Topic
            {
                Id = 300,
                FieldId = 37,
                Name = "Rhythm, Melody & Music Basics",
            },
            new Topic
            {
                Id = 301,
                FieldId = 37,
                Name = "Music Theory & Composition",
            },
            new Topic
            {
                Id = 302,
                FieldId = 37,
                Name = "Sound Design, Synthesis & Foley",
            },
            new Topic
            {
                Id = 303,
                FieldId = 37,
                Name = "Audio DSP & Live Coding",
            },
            new Topic
            {
                Id = 304,
                FieldId = 37,
                Name = "Ethnomusicology",
            },
            new Topic
            {
                Id = 305,
                FieldId = 37,
                Name = "Acoustics & Psychoacoustics",
            },
            new Topic
            {
                Id = 306,
                FieldId = 37,
                Name = "Cross-Disciplinary & Wildcard",
            },
            new Topic
            {
                Id = 307,
                FieldId = 37,
                Name = "Music & Audio Memes",
            },
            // 38. Film Theater & Performing Arts (FieldId = 38)
            new Topic
            {
                Id = 308,
                FieldId = 38,
                Name = "Screenwriting & Dramaturgy",
            },
            new Topic
            {
                Id = 309,
                FieldId = 38,
                Name = "Cinematography, Editing & Lighting",
            },
            new Topic
            {
                Id = 310,
                FieldId = 38,
                Name = "Choreography & Movement Arts",
            },
            new Topic
            {
                Id = 311,
                FieldId = 38,
                Name = "Stagecraft & Interactive Theater",
            },
            new Topic
            {
                Id = 312,
                FieldId = 38,
                Name = "Documentary & Non-Fiction Film",
            },
            new Topic
            {
                Id = 313,
                FieldId = 38,
                Name = "Cross-Disciplinary & Wildcard",
            },
            new Topic
            {
                Id = 314,
                FieldId = 38,
                Name = "Film & Stage Memes",
            },
            // 39. Industrial, Spatial & Graphic Design (FieldId = 39)
            new Topic
            {
                Id = 315,
                FieldId = 39,
                Name = "Layout, Color & Design Basics",
            },
            new Topic
            {
                Id = 316,
                FieldId = 39,
                Name = "Typography & Editorial Systems",
            },
            new Topic
            {
                Id = 317,
                FieldId = 39,
                Name = "Product & Industrial Design",
            },
            new Topic
            {
                Id = 318,
                FieldId = 39,
                Name = "Design Systems & Visual Identity",
            },
            new Topic
            {
                Id = 319,
                FieldId = 39,
                Name = "Wayfinding & Environmental Graphics",
            },
            new Topic
            {
                Id = 320,
                FieldId = 39,
                Name = "Circular & Sustainable Design",
            },
            new Topic
            {
                Id = 321,
                FieldId = 39,
                Name = "Cross-Disciplinary & Wildcard",
            },
            new Topic
            {
                Id = 322,
                FieldId = 39,
                Name = "Design & Typography Memes",
            },
            // 40. Architecture (FieldId = 40)
            new Topic
            {
                Id = 323,
                FieldId = 40,
                Name = "Parametric & Computational Architecture",
            },
            new Topic
            {
                Id = 324,
                FieldId = 40,
                Name = "Urban Design & Smart Cities",
            },
            new Topic
            {
                Id = 325,
                FieldId = 40,
                Name = "Vernacular & Bioclimatic Architecture",
            },
            new Topic
            {
                Id = 326,
                FieldId = 40,
                Name = "Spatial Theory & Architectural History",
            },
            new Topic
            {
                Id = 327,
                FieldId = 40,
                Name = "Landscape & Ecological Urbanism",
            },
            new Topic
            {
                Id = 328,
                FieldId = 40,
                Name = "Cross-Disciplinary & Wildcard",
            },
            new Topic
            {
                Id = 329,
                FieldId = 40,
                Name = "Architecture Memes & Humor",
            },
            // 41. Creative Coding & Generative Art (FieldId = 41)
            new Topic
            {
                Id = 330,
                FieldId = 41,
                Name = "Visual Code & Beginner Sketches",
            },
            new Topic
            {
                Id = 331,
                FieldId = 41,
                Name = "Shaders, WebGL & 3D Graphics",
            },
            new Topic
            {
                Id = 332,
                FieldId = 41,
                Name = "Procedural Generation & Algorithmic Art",
            },
            new Topic
            {
                Id = 333,
                FieldId = 41,
                Name = "Interactive & Kinetic Installations",
            },
            new Topic
            {
                Id = 334,
                FieldId = 41,
                Name = "Projection Mapping & Light Art",
            },
            new Topic
            {
                Id = 335,
                FieldId = 41,
                Name = "Pen Plotters & Physical Output",
            },
            new Topic
            {
                Id = 336,
                FieldId = 41,
                Name = "Cross-Disciplinary & Wildcard",
            },
            new Topic
            {
                Id = 337,
                FieldId = 41,
                Name = "Creative Coding Memes",
            },
            // 42. XR, Games & Interactive Design (FieldId = 42)
            new Topic
            {
                Id = 338,
                FieldId = 42,
                Name = "Indie Game Making & Design Basics",
            },
            new Topic
            {
                Id = 339,
                FieldId = 42,
                Name = "Game Mechanics & Systems Design",
            },
            new Topic
            {
                Id = 340,
                FieldId = 42,
                Name = "Virtual & Augmented Reality (VR/AR)",
            },
            new Topic
            {
                Id = 341,
                FieldId = 42,
                Name = "Worldbuilding & Narrative Design",
            },
            new Topic
            {
                Id = 342,
                FieldId = 42,
                Name = "Spatial Audio & Haptics",
            },
            new Topic
            {
                Id = 343,
                FieldId = 42,
                Name = "Serious Games & Educational Simulations",
            },
            new Topic
            {
                Id = 344,
                FieldId = 42,
                Name = "Cross-Disciplinary & Wildcard",
            },
            new Topic
            {
                Id = 345,
                FieldId = 42,
                Name = "XR & Game Dev Memes",
            },
            // 43. Digital Humanities (FieldId = 43)
            new Topic
            {
                Id = 346,
                FieldId = 43,
                Name = "Text Mining & Corpus Linguistics",
            },
            new Topic
            {
                Id = 347,
                FieldId = 43,
                Name = "Cultural Analytics",
            },
            new Topic
            {
                Id = 348,
                FieldId = 43,
                Name = "Historical GIS & Spatial Humanities",
            },
            new Topic
            {
                Id = 349,
                FieldId = 43,
                Name = "Digital Archives & Preservation",
            },
            new Topic
            {
                Id = 350,
                FieldId = 43,
                Name = "Critical Code & Software Studies",
            },
            new Topic
            {
                Id = 351,
                FieldId = 43,
                Name = "Cross-Disciplinary & Wildcard",
            },
            new Topic
            {
                Id = 352,
                FieldId = 43,
                Name = "Digital Humanities Memes",
            },
            // 44. Computational Social Science (FieldId = 44)
            new Topic
            {
                Id = 353,
                FieldId = 44,
                Name = "Agent-Based Modeling",
            },
            new Topic
            {
                Id = 354,
                FieldId = 44,
                Name = "Social Network Analysis",
            },
            new Topic
            {
                Id = 355,
                FieldId = 44,
                Name = "Computational Demography",
            },
            new Topic
            {
                Id = 356,
                FieldId = 44,
                Name = "Online Communities & Collective Behavior",
            },
            new Topic
            {
                Id = 357,
                FieldId = 44,
                Name = "Digital Trace Data & Ethics",
            },
            new Topic
            {
                Id = 358,
                FieldId = 44,
                Name = "Cross-Disciplinary & Wildcard",
            },
            new Topic
            {
                Id = 359,
                FieldId = 44,
                Name = "CompSocial Memes & Humor",
            },
            // 45. Bio-Art & Design Fiction (FieldId = 45)
            new Topic
            {
                Id = 360,
                FieldId = 45,
                Name = "Speculative Futures & Worldbuilding",
            },
            new Topic
            {
                Id = 361,
                FieldId = 45,
                Name = "Living Media & Biodesign",
            },
            new Topic
            {
                Id = 362,
                FieldId = 45,
                Name = "Mycelium & Grown Materials",
            },
            new Topic
            {
                Id = 363,
                FieldId = 45,
                Name = "Critical Design & Provotypes",
            },
            new Topic
            {
                Id = 364,
                FieldId = 45,
                Name = "Counter-Archives & Speculative Artifacts",
            },
            new Topic
            {
                Id = 365,
                FieldId = 45,
                Name = "Cross-Disciplinary & Wildcard",
            },
            new Topic
            {
                Id = 366,
                FieldId = 45,
                Name = "Speculative & Bio-Art Memes",
            },
            // 46. Learning Science & Pedagogy (FieldId = 46)
            new Topic
            {
                Id = 367,
                FieldId = 46,
                Name = "Study Habits & Effective Learning Basics",
            },
            new Topic
            {
                Id = 368,
                FieldId = 46,
                Name = "Active & Inquiry-Based Learning",
            },
            new Topic
            {
                Id = 369,
                FieldId = 46,
                Name = "Curriculum & Instructional Design",
            },
            new Topic
            {
                Id = 370,
                FieldId = 46,
                Name = "Formative Assessment & Feedback",
            },
            new Topic
            {
                Id = 371,
                FieldId = 46,
                Name = "Cognitive Apprenticeship & Scaffolding",
            },
            new Topic
            {
                Id = 372,
                FieldId = 46,
                Name = "Peer Learning & Studio Critiques",
            },
            new Topic
            {
                Id = 373,
                FieldId = 46,
                Name = "Cross-Disciplinary & Wildcard",
            },
            new Topic
            {
                Id = 374,
                FieldId = 46,
                Name = "Academia & Classroom Memes",
            },
            // 47. EdTech & Personal Knowledge Management (FieldId = 47)
            new Topic
            {
                Id = 375,
                FieldId = 47,
                Name = "Spaced Repetition & Memory Systems",
            },
            new Topic
            {
                Id = 376,
                FieldId = 47,
                Name = "Zettelkasten & Networked Note-Taking",
            },
            new Topic
            {
                Id = 377,
                FieldId = 47,
                Name = "Interactive Explorable Explanations",
            },
            new Topic
            {
                Id = 378,
                FieldId = 47,
                Name = "Open Educational Resources (OER)",
            },
            new Topic
            {
                Id = 379,
                FieldId = 47,
                Name = "AI Tutors & Adaptive Learning",
            },
            new Topic
            {
                Id = 380,
                FieldId = 47,
                Name = "Cross-Disciplinary & Wildcard",
            },
            new Topic
            {
                Id = 381,
                FieldId = 47,
                Name = "Note-Taking & PKM Memes",
            },
            // 48. Research Methods & Meta-Science (FieldId = 48)
            new Topic
            {
                Id = 382,
                FieldId = 48,
                Name = "How to Read Papers & Find Sources",
            },
            new Topic
            {
                Id = 383,
                FieldId = 48,
                Name = "Reproducibility & Open Science",
            },
            new Topic
            {
                Id = 384,
                FieldId = 48,
                Name = "Experimental & Survey Design",
            },
            new Topic
            {
                Id = 385,
                FieldId = 48,
                Name = "Peer Review & Publishing Reform",
            },
            new Topic
            {
                Id = 386,
                FieldId = 48,
                Name = "Systematic Reviews & Meta-Analysis",
            },
            new Topic
            {
                Id = 387,
                FieldId = 48,
                Name = "Qualitative Coding & Mixed Methods",
            },
            new Topic
            {
                Id = 388,
                FieldId = 48,
                Name = "Cross-Disciplinary & Wildcard",
            },
            new Topic
            {
                Id = 389,
                FieldId = 48,
                Name = "Peer Review & Research Memes",
            },
            // 49. Venture, Product & Strategy (FieldId = 49)
            new Topic
            {
                Id = 390,
                FieldId = 49,
                Name = "Idea Validation & First Projects",
            },
            new Topic
            {
                Id = 391,
                FieldId = 49,
                Name = "Problem Discovery & User Research",
            },
            new Topic
            {
                Id = 392,
                FieldId = 49,
                Name = "Product Strategy & Roadmapping",
            },
            new Topic
            {
                Id = 393,
                FieldId = 49,
                Name = "Bootstrapping & Indie Hacking",
            },
            new Topic
            {
                Id = 394,
                FieldId = 49,
                Name = "Social Enterprise & Non-Profits",
            },
            new Topic
            {
                Id = 395,
                FieldId = 49,
                Name = "Grants, Fellowships & R&D Funding",
            },
            new Topic
            {
                Id = 396,
                FieldId = 49,
                Name = "Cross-Disciplinary & Wildcard",
            },
            new Topic
            {
                Id = 397,
                FieldId = 49,
                Name = "Startup & Founder Memes",
            },
            // 50. Maker Culture & Field Craft (FieldId = 50)
            new Topic
            {
                Id = 398,
                FieldId = 50,
                Name = "Hand Tools & Beginner Workshop Basics",
            },
            new Topic
            {
                Id = 399,
                FieldId = 50,
                Name = "Woodworking & Joinery",
            },
            new Topic
            {
                Id = 400,
                FieldId = 50,
                Name = "Metalworking & Machining",
            },
            new Topic
            {
                Id = 401,
                FieldId = 50,
                Name = "Textiles, Weaving & Soft Craft",
            },
            new Topic
            {
                Id = 402,
                FieldId = 50,
                Name = "DIY Lab & Studio Equipment",
            },
            new Topic
            {
                Id = 403,
                FieldId = 50,
                Name = "Repair, Right-to-Repair & Upcycling",
            },
            new Topic
            {
                Id = 404,
                FieldId = 50,
                Name = "Cross-Disciplinary & Wildcard",
            },
            new Topic
            {
                Id = 405,
                FieldId = 50,
                Name = "Workshop & DIY Memes",
            },
            // 51. Exercise Physiology & Conditioning (FieldId = 51)
            new Topic
            {
                Id = 406,
                FieldId = 51,
                Name = "Beginner Fitness, Walking & Base Building",
            },
            new Topic
            {
                Id = 407,
                FieldId = 51,
                Name = "Aerobic & Anaerobic Thresholds",
            },
            new Topic
            {
                Id = 408,
                FieldId = 51,
                Name = "Strength & Hypertrophy Science",
            },
            new Topic
            {
                Id = 409,
                FieldId = 51,
                Name = "Periodization & Training Blocks",
            },
            new Topic
            {
                Id = 410,
                FieldId = 51,
                Name = "Endurance & VO2 Max Conditioning",
            },
            new Topic
            {
                Id = 411,
                FieldId = 51,
                Name = "Environmental Adaptation (Heat & Altitude)",
            },
            new Topic
            {
                Id = 412,
                FieldId = 51,
                Name = "Cross-Disciplinary & Wildcard",
            },
            new Topic
            {
                Id = 413,
                FieldId = 51,
                Name = "Conditioning & Gym Memes",
            },
            // 52. Biomechanics & Movement Analysis (FieldId = 52)
            new Topic
            {
                Id = 414,
                FieldId = 52,
                Name = "Kinematics & Kinetics",
            },
            new Topic
            {
                Id = 415,
                FieldId = 52,
                Name = "Gait & Running Mechanics",
            },
            new Topic
            {
                Id = 416,
                FieldId = 52,
                Name = "Throwing, Jumping & Striking Mechanics",
            },
            new Topic
            {
                Id = 417,
                FieldId = 52,
                Name = "Motion Capture & Force Plate Analysis",
            },
            new Topic
            {
                Id = 418,
                FieldId = 52,
                Name = "Movement Efficiency & Footwear",
            },
            new Topic
            {
                Id = 419,
                FieldId = 52,
                Name = "Cross-Disciplinary & Wildcard",
            },
            new Topic
            {
                Id = 420,
                FieldId = 52,
                Name = "Biomechanics Memes & Humor",
            },
            // 53. Sports Medicine, Recovery & Injury Prevention (FieldId = 53)
            new Topic
            {
                Id = 421,
                FieldId = 53,
                Name = "Tendon, Ligament & Joint Rehab",
            },
            new Topic
            {
                Id = 422,
                FieldId = 53,
                Name = "Load Management & Overtraining",
            },
            new Topic
            {
                Id = 423,
                FieldId = 53,
                Name = "Mobility & Warm-Up Protocols",
            },
            new Topic
            {
                Id = 424,
                FieldId = 53,
                Name = "Sleep & Autonomic Recovery",
            },
            new Topic
            {
                Id = 425,
                FieldId = 53,
                Name = "Concussion & Return-to-Play",
            },
            new Topic
            {
                Id = 426,
                FieldId = 53,
                Name = "Cross-Disciplinary & Wildcard",
            },
            new Topic
            {
                Id = 427,
                FieldId = 53,
                Name = "Sports Med & Rehab Memes",
            },
            // 54. Sports Nutrition & Ergogenics (FieldId = 54)
            new Topic
            {
                Id = 428,
                FieldId = 54,
                Name = "Macronutrient Timing & Energy Availability",
            },
            new Topic
            {
                Id = 429,
                FieldId = 54,
                Name = "Hydration & Electrolyte Balance",
            },
            new Topic
            {
                Id = 430,
                FieldId = 54,
                Name = "Evidence-Based Ergogenic Aids",
            },
            new Topic
            {
                Id = 431,
                FieldId = 54,
                Name = "Body Composition & Weight Management",
            },
            new Topic
            {
                Id = 432,
                FieldId = 54,
                Name = "Endurance Fueling & Gut Training",
            },
            new Topic
            {
                Id = 433,
                FieldId = 54,
                Name = "Cross-Disciplinary & Wildcard",
            },
            new Topic
            {
                Id = 434,
                FieldId = 54,
                Name = "Sports Nutrition Memes",
            },
            // 55. Sport Psychology & Motor Learning (FieldId = 55)
            new Topic
            {
                Id = 435,
                FieldId = 55,
                Name = "Skill Acquisition & Motor Control",
            },
            new Topic
            {
                Id = 436,
                FieldId = 55,
                Name = "Attentional Focus & Flow States",
            },
            new Topic
            {
                Id = 437,
                FieldId = 55,
                Name = "Competitive Anxiety & Resilience",
            },
            new Topic
            {
                Id = 438,
                FieldId = 55,
                Name = "Pre-Performance Routines & Imagery",
            },
            new Topic
            {
                Id = 439,
                FieldId = 55,
                Name = "Team Cohesion & Coaching Dynamics",
            },
            new Topic
            {
                Id = 440,
                FieldId = 55,
                Name = "Cross-Disciplinary & Wildcard",
            },
            new Topic
            {
                Id = 441,
                FieldId = 55,
                Name = "Sport Psych Memes & Humor",
            },
            // 56. Sports Analytics, Tech & Coaching (FieldId = 56)
            new Topic
            {
                Id = 442,
                FieldId = 56,
                Name = "GPS, IMU & Telemetry Tracking",
            },
            new Topic
            {
                Id = 443,
                FieldId = 56,
                Name = "Performance Testing & Profiling",
            },
            new Topic
            {
                Id = 444,
                FieldId = 56,
                Name = "Tactical & Match Video Analysis",
            },
            new Topic
            {
                Id = 445,
                FieldId = 56,
                Name = "Coaching Pedagogy & Practice Design",
            },
            new Topic
            {
                Id = 446,
                FieldId = 56,
                Name = "Talent Identification & Development",
            },
            new Topic
            {
                Id = 447,
                FieldId = 56,
                Name = "Cross-Disciplinary & Wildcard",
            },
            new Topic
            {
                Id = 448,
                FieldId = 56,
                Name = "Sports Analytics & Coaching Memes",
            },
        ]);
    }
}
