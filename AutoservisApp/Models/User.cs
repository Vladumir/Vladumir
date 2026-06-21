using System;

namespace AutoservisApp.Models
{
    public enum UserRole
    {
        Administrator,
        Receiver,      
        RepairMaster   
    }

    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public UserRole Role { get; set; }
        public string FullName { get; set; }
    }

    public enum OrderStatus
    {
        Created,     
        InRepair,     
        Ready             }

    public class Order
    {
        public int Id { get; set; }
        public string ClientName { get; set; }
        public string ClientPhone { get; set; }
        public string CarModel { get; set; }
        public string LicensePlate { get; set; }
        public string RepairType { get; set; }
        public double StandardHours { get; set; }
        public OrderStatus Status { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? DueDate { get; set; }
        public int? AssignedMasterId { get; set; }
        public string AssignedMasterName { get; set; }
        public int? ShiftId { get; set; }
        public string Description { get; set; }
        public decimal TotalCost { get; set; }
    }



    public class Shift
    {
        public int Id { get; set; }
        public DateTime ShiftDate { get; set; }
        public int MasterId { get; set; }
        public string MasterName { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public bool IsActive { get; set; }
        public int OrdersCount { get; set; }
    }




}