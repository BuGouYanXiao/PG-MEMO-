using System;
using System.Collections.Generic;

namespace PG_MEMO.Models;

public partial class Memo
{
    public int MemoId { get; set; }

    public DateTime MemoDate { get; set; }

    public string MemoInfo { get; set; } = null!;
}
