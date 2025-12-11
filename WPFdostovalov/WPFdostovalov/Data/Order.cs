namespace WPFdostovalov.Data
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Order
    {
        public int OrderId { get; set; }

        public int? ClienId { get; set; }

        public int? Roomid { get; set; }

        public int? Userd { get; set; }

        public int? CardId { get; set; }

        public DateTime? CheckIn { get; set; }

        public DateTime? CheckOut { get; set; }

        public virtual Cardid Cardid1 { get; set; }

        public virtual Client Client { get; set; }

        public virtual Room Room { get; set; }

        public virtual User User { get; set; }
    }
}
