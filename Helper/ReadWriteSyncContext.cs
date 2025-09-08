using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuikerLoad.Helper
{
    public class ReadWriteSyncContext
    {
        /// <summary>
        /// 控制是否允许读取，默认允许
        /// </summary>
        public ManualResetEventSlim ReadPauseEvent { get; } = new ManualResetEventSlim(true);

        /// <summary>
        /// 标志当前是否正在写入（用于前端 UI 或调试）
        /// </summary>
        public volatile bool IsWriting = false;

        public SemaphoreSlim SerialAccessLock { get; } = new(1, 1);  // 串口读写互斥锁
    }
}