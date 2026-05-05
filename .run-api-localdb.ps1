$env:ConnectionStrings__DefaultConnection='Server=(localdb)\MSSQLLocalDB;Database=EcommerceNaderDb;Trusted_Connection=True;TrustServerCertificate=True'
dotnet run --no-build --project src/API/API.csproj --urls http://localhost:5010
