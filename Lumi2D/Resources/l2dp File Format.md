Lumi2D has its own resource package format called Lumi2D Package with the file extension .l2dp (l2d = Lumi2D p = Package). This file is produced by the Lumi2D.Packer project and read by Lumi2D but it's possible to make your own writers / readers. This file can include any named data you so please, but Lumi2D.Packer only supports files.

The file format is very, very simple. The layout is as listed below. Note: every element is written/read using it's corresponding `BinaryReader/Writer.ReadX/Write` except for strings, which have a UInt16 attached to the front and then UTF8 encoded characters. Please keep this in mind when a string is mentioned. Numbers are also little-endian

Here is how strings are saved:

| Value | Data | Description |
| ----- | ---- | ----------- |
| Length | UInt16 | The length of the string. |
| String | **Length** bytes | A UTF-8 encoded byte array of the string data |

Any mention of string refers to this.

Structure of a Lumi2D Package V1 header (.l2dp)

| Value | Data | Description |
| ----- | ---- | ----------- |
| Signature | 10 bytes | the utf-8 characters "LUMI2DPAKG". A signature to ensure file validity |
| Version  | UInt32 | The version number. For now this is always 1 |
| Entry count | UInt32 | The number of entries there are |
| Entry size | UInt64 | The size of the entry data (where all data about each entry is stored) |
| Data start | UInt64 | where raw data actually starts|

This makes for a total size of 34 bytes in the header. After the header, the entry data starts. The actual raw data starts after 28 + entry size bytes. Each entry is laid out like so:

| Value | Data | Description |
| ----- | ---- | ----------- |
| Name | string | The entry name |
| Size  | UInt64 | The uncompressed size of the entry |
| Compressed Size | UInt64 | The compressed size of the entry |
| Offset | UInt64 | The byte offset from the |
| Compressed | bool (byte) | If this entry is compressed with DEFLATE compression |

An entry has no fixed size due to the name, but the name should never be more than 65,538 bytes long and no less than 3, meaning one entry data could be anywhere from 28 - 65,563 bytes long.

After the entry data the raw data that each entry corresponds to is laid out in memory which is the remainder of the file. To seek to the data an entry corresponds to use header size (28) + entry size (from the header). To then read this data you want to each Size bytes.

Notes: Despite using 64-bit numbers for size, compressed size, and offset, .NET collections only support up to 2,147,483,591 elements, meaning we only get that many bytes per entry. There are work arounds for this but they are quite a bit of work to do, so for now this is our max size per entry.