mkdir -p tmp_test1 tmp_test2

# Test Contrul_tester
cat << 'CSPROJ' > tmp_test1/tmp.csproj
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net8.0</TargetFramework>
    <EnableDefaultCompileItems>false</EnableDefaultCompileItems>
  </PropertyGroup>
  <ItemGroup>
    <Compile Include="Program.cs" />
    <Compile Include="../Contrul_tester/MainFunction.cs" />
  </ItemGroup>
</Project>
CSPROJ
cat << 'PROG' > tmp_test1/Program.cs
namespace Contrul_tester {
    public enum DriveMode { FourWS, Pivot, Crab }
    class Program { static void Main() {} }
}
PROG

cd tmp_test1 && dotnet build && cd ..

# Test Contrul_tester_WinForms
cat << 'CSPROJ' > tmp_test2/tmp.csproj
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net8.0</TargetFramework>
    <EnableDefaultCompileItems>false</EnableDefaultCompileItems>
  </PropertyGroup>
  <ItemGroup>
    <Compile Include="Program.cs" />
    <Compile Include="../Contrul_tester_WinForms/MainFunction.cs" />
  </ItemGroup>
</Project>
CSPROJ
cat << 'PROG' > tmp_test2/Program.cs
namespace Contrul_tester {
    public enum DriveMode { FourWS, Pivot, Crab }
    class Program { static void Main() {} }
}
PROG

cd tmp_test2 && dotnet build && cd ..
