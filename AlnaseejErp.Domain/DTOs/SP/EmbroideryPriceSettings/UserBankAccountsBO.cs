using System;
using System.Collections;

namespace MgateCMS.BusinessObjects.Admin
{
    [Serializable]
    public class UserBankAccountsBO
    {

        /// <summary>
        /// Summary description for UserBankAccountsBO
        /// </summary>
        #region Private Variables
        private Int32 _UserID;
        private String _BanckAccountID;
        private Boolean _Bind;

        #endregion

        #region Public Search Variables
        public Boolean SearchUserID = false;
        public Boolean SearchBanckAccountID = false;
        public Boolean SearchBind = false;
        public Int32 SearchTopX = 0;

        #endregion

        #region Public Properties
        public Int32 UserID
        {
            get
            {
                return _UserID;
            }
            set
            {
                _UserID = value;
            }
        }
        public String BanckAccountID
        {
            get
            {
                return _BanckAccountID;
            }
            set
            {
                _BanckAccountID = value;
            }
        }
        public Boolean Bind
        {
            get
            {
                return _Bind;
            }
            set
            {
                _Bind = value;
            }
        }

        #endregion

    }
}