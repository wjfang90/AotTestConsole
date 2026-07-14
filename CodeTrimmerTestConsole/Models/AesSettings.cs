using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodeTrimmerTestConsole.Models {
    public class AesSettings {
        public string? Key { get; set; }
        public string? Iv { get; set; }
        public AesMode Mode { get; set; }

        public AesPadding Padding { get; set; }

        public AesOutput OutPut { get; set; }
        public AesEncoding Encoding { get; set; }
    }

    public enum AesMode {
        ECB = 0,
        CBC = 1,
        CTR = 2,
        OFB = 4,
        CFB = 8
    }

    public enum AesPadding {
        None = 0,
        Zero = 1,
        Pkcs5 = 2,
        Pkcs7 = 4,
        Iso10126 = 8,
        Ansix923 = 16
    }

    public enum AesOutput {
        Base64 = 0,
        Hex = 1
    }

    public enum AesEncoding {
        GB2312 = 0,
        GBK = 1,
        GB18030 = 2,
        UTF8 = 4,
        ISO_8859_1 = 8
    }
}
