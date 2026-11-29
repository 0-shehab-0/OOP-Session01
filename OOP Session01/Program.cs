#region Quistion 1
//Question 1 Consider the following code: 
//public struct DeliveryAddress
//{
//    public string City;
//    public string Street;
//}
//public class Customer
//{
//    public string Name;
//}
//a) What happens when a DeliveryAddress variable is copied into another variable and the copy is modified? 
//b) What happens when a Customer variable is copied into another variable and one variable modifies the object? in arabic

//a) لن تتاثر النسخه الاصليه لان struct value type
//b) لو عدلنا في متغير هيتعدل في المتغير الاخر class referenec type



#endregion

#region Quistion 2
//Consider the following class: 
//public class Shipment
//{
//    public string Description;
//    public double Weight;
//    public decimal DeliveryFee;
//}
//a) Identify at least three problems with this design from an encapsulation perspective. 
//b) How can private fields and public properties improve this design ?

//a_1 Public Fields
//2 No Data Validation
//3 No Control Over Data

//b) هنحولهم ل private ونستخدم public properties للوصل اليهم

#endregion




