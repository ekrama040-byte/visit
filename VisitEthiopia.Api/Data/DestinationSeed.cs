using VisitEthiopia.Api.Models;

namespace VisitEthiopia.Api.Data;

public static class DestinationSeed
{
    public static List<Destination> GetDestinations() =>
    [
        new Destination
        {
            Id = 1,
            Name = "Rock-Hewn Churches of Lalibela",
            Region = "Amhara",
            CityOrTown = "Lalibela",
            Latitude = 12.0319,
            Longitude = 39.0476,
            ShortTagline = "11 medieval monolithic churches carved from solid rock",
            Description = "A UNESCO World Heritage site featuring eleven 12th-century monolithic churches connected by subterranean tunnels, including the iconic cross-shaped Bete Giyorgis.",
            BestSeason = "October to March",
            ThumbnailUrl = "/images/destinations/lalibela-thumb.jpg",
            Photos =
            [
                new DestinationPhoto { Id = 1, DestinationId = 1, Url = "/images/destinations/lalibela-1.jpg", Caption = "Bete Giyorgis viewed from above" },
                new DestinationPhoto { Id = 2, DestinationId = 1, Url = "/images/destinations/lalibela-2.jpg", Caption = "Morning ceremony in the courtyard" }
            ],
            Reviews =
            [
                new Review { Id = 1, DestinationId = 1, VisitorId = 10, VisitorName = "Sara M.", Rating = 5, Comment = "Breathtaking architecture. Go early at sunrise for the quietest experience.", CreatedAtUtc = DateTime.UtcNow.AddDays(-12) },
                new Review { Id = 2, DestinationId = 1, VisitorId = 11, VisitorName = "Daniel K.", Rating = 5, Comment = "Incredible history, though wear good walking shoes for the uneven stone steps.", CreatedAtUtc = DateTime.UtcNow.AddDays(-5) }
            ],
            AiSummary = new AiReviewSummary(
                ReviewSentiment.Positive,
                "Visitors consistently praise the remarkable medieval rock-cut architecture and peaceful early-morning atmosphere.",
                ["Monolithic rock architecture", "Peaceful sunrise visits"],
                ["Uneven stone steps—wear sturdy shoes"],
                DateTime.UtcNow.AddDays(-1))
        },
        new Destination
        {
            Id = 2,
            Name = "Simien Mountains National Park",
            Region = "Amhara",
            CityOrTown = "Debark",
            Latitude = 13.1833,
            Longitude = 38.0667,
            ShortTagline = "Dramatic highland escarpments and endemic Gelada baboons",
            Description = "Known as the 'Roof of Africa', the Simien Mountains offer jagged peaks, deep valleys, and wildlife found nowhere else on Earth including Gelada baboons and Walia ibex.",
            BestSeason = "October to February",
            ThumbnailUrl = "/images/destinations/simien-thumb.jpg",
            Photos =
            [
                new DestinationPhoto { Id = 3, DestinationId = 2, Url = "/images/destinations/simien-1.jpg", Caption = "Escarpment ridge near Sankaber" }
            ],
            Reviews =
            [
                new Review { Id = 3, DestinationId = 2, VisitorId = 12, VisitorName = "Liam T.", Rating = 5, Comment = "Unforgettable trekking and close-up views of Gelada troops. Nights get very cold.", CreatedAtUtc = DateTime.UtcNow.AddDays(-8) }
            ]
        },
        new Destination
        {
            Id = 3,
            Name = "Fasil Ghebbi (Royal Enclosure)",
            Region = "Amhara",
            CityOrTown = "Gondar",
            Latitude = 12.6080,
            Longitude = 37.4697,
            ShortTagline = "17th-century fortified castle complex",
            Description = "The walled royal fortress of Emperor Fasilides and his successors, blending Ethiopian, Portuguese, and Indian architectural influences.",
            BestSeason = "October to April",
            ThumbnailUrl = "/images/destinations/gondar-thumb.jpg"
        },
        new Destination
        {
            Id = 4,
            Name = "Entoto Natural Park",
            Region = "Addis Ababa",
            CityOrTown = "Addis Ababa",
            Latitude = 9.0833,
            Longitude = 38.7667,
            ShortTagline = "Eucalyptus-forested mountain overlooking the capital",
            Description = "A highland park on Mount Entoto offering panoramic views of Addis Ababa, forest trails, coffee stops, and historic royal sites.",
            BestSeason = "Year-round (best October to May)",
            ThumbnailUrl = "/images/destinations/entoto-thumb.jpg"
        },
        new Destination
        {
            Id = 5,
            Name = "Bale Mountains National Park",
            Region = "Oromia",
            CityOrTown = "Dinsho",
            Latitude = 7.0833,
            Longitude = 39.7833,
            ShortTagline = "Afro-alpine plateau and home of the Ethiopian wolf",
            Description = "Spans the Sanetti Plateau and the lush Harenna Forest, protecting the largest remaining population of the endangered Ethiopian wolf.",
            BestSeason = "November to March",
            ThumbnailUrl = "/images/destinations/bale-thumb.jpg"
        },
        new Destination
        {
            Id = 6,
            Name = "Danakil Depression & Erta Ale",
            Region = "Afar",
            CityOrTown = "Semera / Hamed Ela",
            Latitude = 14.2417,
            Longitude = 40.3000,
            ShortTagline = "Colorful sulfur springs, salt flats, and active lava lake",
            Description = "One of the lowest and hottest places on Earth, famous for the surreal hydrothermal fields of Dallol and the persistent lava lake of Erta Ale.",
            BestSeason = "November to February",
            ThumbnailUrl = "/images/destinations/danakil-thumb.jpg"
        },
        new Destination
        {
            Id = 7,
            Name = "Lake Tana & Blue Nile Falls",
            Region = "Amhara",
            CityOrTown = "Bahir Dar",
            Latitude = 11.5936,
            Longitude = 37.3908,
            ShortTagline = "Island monasteries and the dramatic Tis Issat waterfall",
            Description = "Ethiopia's largest lake, dotted with centuries-old island monasteries, and the source of the Blue Nile river.",
            BestSeason = "September to January",
            ThumbnailUrl = "/images/destinations/tana-thumb.jpg"
        }
    ];
}