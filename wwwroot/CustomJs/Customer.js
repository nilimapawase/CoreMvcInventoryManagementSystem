const fetchCustomers = async () => {
    // alert("Called");
    // const response=await fetch("https:localhost:7127/Customer/GetCustomers");
    const response = await fetch("/Customer/GetCustomers", {
        method: "get",
        headers: {
            "content-type": "application/json"
        }
    });
    // const data=await response;
    // console.log(data);
    // console.log(data.status);
    const customers = await response.json();
    // console.log(customers);

    var data = ""
    customers.forEach(function (d, k) {
        // console.log(k);  //index
        // console.log(d);  // value
        data += "<tr><td>" + (k + 1) + "</td><td>" + d.customerName + "</td><td>" + d.emailAddress + "</td><td>" + d.mobileNumber + "</td><td>" + d.city + "</td><td><input type='button' value='View' class='btn btn-info btn-sm' onclick='ViewCustomer(" + d.customerId + ")'/>" + "&nbsp" + "<input type='button' value='Delete' class='btn btn-danger btn-sm' onclick='DeleteCustomer(" + d.customerId + ")'/></td></tr>"
    })
    document.getElementById("tbldata").innerHTML = data;
}
fetchCustomers();

const AddCustomer = async () => {
    // alert("Called");
    var id = document.getElementById("cid").value;
    var name = document.getElementById("cname").value;
    var email = document.getElementById("emailaddress").value;
    var mobile = document.getElementById("mobilenumber").value;
    var city = document.getElementById("city").value;


    var c = {
        "CustomerName": name,
        "EmailAddress": email,
        "MobileNumber": mobile,
        "City": city
    };
    const response = await fetch("/Customer/AddNewCustomer", {  //when use same server
        method: "post",
        body: JSON.stringify(c),
        headers: {
            "content-type": "application/json"
        }
    });
    const obj = await response.json();
    console.log(obj);
    alert("Customer Added Successfully");
    ClearData();
    fetchCustomers();
}

const ViewCustomer = async (cid) => {
    // alert(cid);
    const response = await fetch("/Customer/GetCustomerById/" + cid, {
        method: "get",
        headers: {
            "content-type": "application/json"
        }
    });
    const c = await response.json();
    document.getElementById("cid").value = c.customerId;
    document.getElementById("cname").value = c.customerName;
    document.getElementById("emailaddress").value = c.emailAddress;
    document.getElementById("mobilenumber").value = c.mobileNumber;
    document.getElementById("city").value = c.city;


    document.getElementById("btnupdate").removeAttribute("hidden");
    document.getElementById("btnsubmit").setAttribute("hidden", "hidden");
}


const UpdateCustomer = async () => {
    var id = document.getElementById("cid").value;
    var name = document.getElementById("cname").value;
    var email = document.getElementById("emailaddress").value;
    var mobile = document.getElementById("mobilenumber").value;
    var city = document.getElementById("city").value;

    var c = {
        "CustomerId":id,
        "CustomerName": name,
        "EmailAddress": email,
        "MobileNumber": mobile,
        "City": city
    };
    const response = await fetch("/Customer/UpdateCustomer", {  //when use same server
        method: "post",
        body: JSON.stringify(c),
        headers: {
            "content-type": "application/json"
        }
    });
    const obj = await response.json();
    console.log(obj);
    alert("Customer Updated Successfully");
    ClearData();
    fetchCustomers();
}

const DeleteCustomer = async (id) => {
    if (confirm("Really want to delete?")) {
        const response = await fetch("/Customer/DeleteCustomer/" + id, {  //when use same server
            method: "post",
            headers: {
                "content-type": "application/json"
            }
        });
        const msg = await response.text();
        // console.log(obj);
        // alert("Customer Updated Successfully");
        alert(msg);
        ClearData();
        fetchCustomers();
    }
}


const ClearData = () => {
    document.getElementById("cid").value = "";
    document.getElementById("cname").value = "";
    document.getElementById("emailaddress").value = "";
    document.getElementById("mobilenumber").value = "";
    document.getElementById("city").value = "";

    document.getElementById("btnsubmit").removeAttribute("hidden");
    document.getElementById("btnupdate").setAttribute("hidden", "hidden");
}
ClearData();