using System.ComponentModel;
using CommunityToolkit.VectorData.Qdrant;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.VectorData;
using Qdrant.Client;
using RAGAPI.Models;

namespace RAGAPI.Tools;

public sealed class DocumentSearchTool
{
    private readonly IEmbeddingGenerator<string, Embedding<float>> _embeddingGenerator;
    private readonly QdrantCollection<Guid, DocumentChunk> _collection;

    public DocumentSearchTool(
        IEmbeddingGenerator<string, Embedding<float>> embeddingGenerator,
        QdrantClient qdrantClient)
    {
        _embeddingGenerator = embeddingGenerator;
        _collection = new QdrantCollection<Guid, DocumentChunk>(
            qdrantClient,
            "documentChunks",
            ownsClient: false);
    }

    [Description("Search the organization's documents for information relevant to the user's question.")]
    public async Task<List<string>> SearchDocumentsAsync(
        [Description("The question or topic to search for.")] string query,
        CancellationToken cancellationToken)
    {
        var embedding = await _embeddingGenerator.GenerateAsync(query);
        var options = new VectorSearchOptions<DocumentChunk>
        {
            ScoreThreshold = 0.5
        };
        var results = new List<string>();

        await foreach (var result in _collection.SearchAsync(
            embedding.Vector,
            top: 5,
            options,
            cancellationToken))
        {
            results.Add(result.Record.Content);
        }

        return results;
    }
}
