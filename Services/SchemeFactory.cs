using SkiaSharp;
using studing.Model;

namespace studing.Services;

public static class SchemeFactory
{
    public static SchemeDefinition CreateLab1Scheme()
    {
        return new SchemeDefinition
        {
            Title = "Лабораторная 1",
            BackgroundImage = "lab1_scheme.png",
            SourceWidth = 1280,
            SourceHeight = 568,

            Points = new List<ConnectionPoint>
            {
                // Источник
                new() { Id = "source_top", X = 148, Y = 186 },
                new() { Id = "source_bottom", X = 148, Y = 535 },

                // Амперметр
                new() { Id = "pa1_left", X = 299, Y = 187 },
                new() { Id = "pa1_right", X = 449, Y = 188 },

                // R1
                new() { Id = "r1_left", X = 595, Y = 189 },
                new() { Id = "r1_right", X = 735, Y = 189 },

                // R2
                new() { Id = "r2_left", X = 958, Y = 189 },
                new() { Id = "r2_right", X = 1078, Y = 189 },

                // Правая верхняя точка возвратной ветви
                new() { Id = "return_top", X = 1231, Y = 189 },

                // Вольтметр PV1
                new() { Id = "pv1_left", X = 574, Y = 44 },
                new() { Id = "pv1_right", X = 748, Y = 44 },

                // Вольтметр PV2
                new() { Id = "pv2_left", X = 944, Y = 44 },
                new() { Id = "pv2_right", X = 1118, Y = 44 }
            },

            CorrectConnections = new List<WireConnection>
            {
                // Основная цепь
                new()
                {
                    FromId = "source_top",
                    ToId = "pa1_left"
                },
                new()
                {
                    FromId = "pa1_right",
                    ToId = "r1_left"
                },
                new()
                {
                    FromId = "r1_right",
                    ToId = "r2_left"
                },
                new()
                {
                    FromId = "r2_right",
                    ToId = "return_top"
                },
                new()
                {
                    FromId = "return_top",
                    ToId = "source_bottom",
                    RoutePoints = new List<SKPoint>
                    {
                        new(1231, 535),
                        new(148, 535)
                    }
                },

                // PV1 параллельно R1
                new()
                {
                    FromId = "pv1_left",
                    ToId = "r1_left",
                    RoutePoints = new List<SKPoint>
                    {
                        new(574, 189)
                    }
                },
                new()
                {
                    FromId = "pv1_right",
                    ToId = "r1_right",
                    RoutePoints = new List<SKPoint>
                    {
                        new(748, 189)
                    }
                },

                // PV2 параллельно R2
                new()
                {
                    FromId = "pv2_left",
                    ToId = "r2_left",
                    RoutePoints = new List<SKPoint>
                    {
                        new(944, 189)
                    }
                },
                new()
                {
                    FromId = "pv2_right",
                    ToId = "r2_right",
                    RoutePoints = new List<SKPoint>
                    {
                        new(1118, 189)
                    }
                }
            }
        };
    }
}