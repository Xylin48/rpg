using System;
using System.Collections.Generic;
using System.Text.Json;
using System.IO;
namespace LifeSim.Engine;
public sealed record AssetProvenance(string Key,string Author,string Source,string License,string Attribution,string Modifications);
public sealed class ProvenanceCatalog
{
    private readonly SortedDictionary<string,AssetProvenance> records=new(StringComparer.Ordinal);
    public void Register(AssetProvenance record)
    {
        ArgumentNullException.ThrowIfNull(record);
        if(string.IsNullOrWhiteSpace(record.Key) || string.IsNullOrWhiteSpace(record.Author) ||
            string.IsNullOrWhiteSpace(record.Source) || string.IsNullOrWhiteSpace(record.License) ||
            record.Attribution is null || record.Modifications is null)
            throw new ArgumentException("Incomplete provenance.");
        records.Add(record.Key,record);
    }
    public AssetProvenance Get(string key)=>records[key];
    public void Write(Stream stream)=>JsonSerializer.Serialize(stream,records.Values,new JsonSerializerOptions{WriteIndented=true});
    public static ProvenanceCatalog Read(Stream stream)
    {
        var entries=JsonSerializer.Deserialize<AssetProvenance[]>(stream)??throw new InvalidDataException("Missing manifest.");
        var catalog=new ProvenanceCatalog();
        foreach(var entry in entries) catalog.Register(entry);
        return catalog;
    }
}
