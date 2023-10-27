using Microsoft.AspNetCore.Mvc.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MuTian.Sky.Uow.Attributes
{
    public class UowConfigAtrribute : Attribute
    {
        private int _timeOut = 30;
        public bool IsTransaction { set; get; }
        public int TimeOut
        {
            set
            {
                if (value <= 0)
                {
                    throw new ArgumentOutOfRangeException("The timeout value cannot be less than 0");
                }
                _timeOut = value;
            }
            get
            {
                return _timeOut;
            }
        }
        public bool IsDisabled { set; get; }
        public UowConfigAtrribute()
        {
            IsTransaction = true;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="isTransaction">是否开启事务</param>
        public UowConfigAtrribute(bool isTransaction)
        {
            IsTransaction = isTransaction;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="isTransaction">是否开启事务</param>
        /// <param name="timeOut">设置超时时间</param>
        public UowConfigAtrribute(bool isTransaction, int timeOut)
        {
            IsTransaction = isTransaction;
            TimeOut = timeOut;
        }
    }
}
