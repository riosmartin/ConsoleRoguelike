using System.Buffers.Binary;

namespace ConsoleRoguelike.Networking.Tests.Framing;

public class MessageFramingTests
{
    private const int MaxSize = 1000;

    private static async Task<MemoryStream> FramesAsync(params byte[][] payloads)
    {
        MemoryStream stream = new MemoryStream();
        foreach (byte[] payload in payloads)
        {
            await MessageFraming.WriteFrameAsync(stream, payload);
        }
        stream.Position = 0;
        return stream;
    }

    [Fact]
    public async Task WriteFrame_IsTheLittleEndianLengthFollowedByThePayload()
    {
        MemoryStream stream = await FramesAsync(new byte[] { 7, 8, 9 });

        Assert.Equal(new byte[] { 3, 0, 0, 0, 7, 8, 9 }, stream.ToArray());
    }

    [Fact]
    public async Task SeveralFrames_AreReadOneByOneAndThenTheEnd()
    {
        MemoryStream stream = await FramesAsync(new byte[] { 1 }, new byte[0], new byte[] { 2, 3 });

        Assert.Equal(new byte[] { 1 }, await MessageFraming.ReadFrameAsync(stream, MaxSize));
        Assert.Empty(await MessageFraming.ReadFrameAsync(stream, MaxSize));
        Assert.Equal(new byte[] { 2, 3 }, await MessageFraming.ReadFrameAsync(stream, MaxSize));
        Assert.Null(await MessageFraming.ReadFrameAsync(stream, MaxSize));
    }

    [Fact]
    public async Task ReadsOfOneByteAtATime_StillGiveWholeFrames()
    {
        byte[] payload = Enumerable.Range(0, 300).Select(x => (byte)x).ToArray();
        TrickleStream stream = new TrickleStream(await FramesAsync(payload, payload));

        Assert.Equal(payload, await MessageFraming.ReadFrameAsync(stream, MaxSize));
        Assert.Equal(payload, await MessageFraming.ReadFrameAsync(stream, MaxSize));
    }

    [Fact]
    public async Task StreamEndingInTheMiddleOfAFrame_Throws()
    {
        await Assert.ThrowsAsync<EndOfStreamException>(() => MessageFraming.ReadFrameAsync(new MemoryStream(new byte[] { 3, 0 }), MaxSize));
        await Assert.ThrowsAsync<EndOfStreamException>(() => MessageFraming.ReadFrameAsync(new MemoryStream(new byte[] { 3, 0, 0, 0, 1 }), MaxSize));
    }

    [Theory]
    [InlineData(MaxSize + 1)]
    [InlineData(int.MaxValue)]
    [InlineData(-1)]
    public async Task LengthBeyondTheLimitOrNegative_IsAProtocolError(int length)
    {
        byte[] header = new byte[4];
        BinaryPrimitives.WriteInt32LittleEndian(header, length);

        await Assert.ThrowsAsync<ProtocolException>(() => MessageFraming.ReadFrameAsync(new MemoryStream(header), MaxSize));
    }

    [Fact]
    public async Task FrameOfExactlyTheLimit_IsRead()
    {
        MemoryStream stream = await FramesAsync(new byte[MaxSize]);

        Assert.Equal(MaxSize, (await MessageFraming.ReadFrameAsync(stream, MaxSize)).Length);
    }
}
