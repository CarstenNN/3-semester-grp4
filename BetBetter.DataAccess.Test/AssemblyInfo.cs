using Xunit.Sdk;
using Xunit.v3;

// For at udelukke risikoen for at vores tests påvirker hinanden,
// så deaktiverer vi muligheden for, at de køres parallelt.
[assembly: Parallelization(Mode = ParallelMode.None)]