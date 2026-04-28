const fetchProducts = async () => {
    // alert("Called");
    // const response=await fetch("https:localhost:7127/Product/GetProducts");
    const response = await fetch("/Product/GetProducts", {
        method: "get",
        headers: {
            "content-type": "application/json"
        }
    });
    // const data=await response;
    // console.log(data);
    // console.log(data.status);
    const products = await response.json();
    // console.log(products);

    var data = ""
    products.forEach(function (d, k) {
        // console.log(k);  //index
        // console.log(d);  // value
        data += "<tr><td>" + (k + 1) + "</td><td>" + d.productName + "</td><td>" + d.rate + "</td><td>" + d.gst + "</td><td>" + d.stockQuantity + "</td><td><input type='button' value='View' class='btn btn-info btn-sm' onclick='ViewProduct(" + d.productId + ")'/>" + "&nbsp" + "<input type='button' value='Delete' class='btn btn-danger btn-sm' onclick='DeleteProduct(" + d.productId + ")'/></td></tr>"
    })
    document.getElementById("tbldata").innerHTML = data;
}
fetchProducts();

const AddProduct = async () => {
    // alert("Called");
    var id = document.getElementById("pid").value;
    var name = document.getElementById("pname").value;
    var rate = document.getElementById("rate").value;
    var gst = document.getElementById("gst").value;
    var stockQ = document.getElementById("stockquantity").value;


    var p = {
        "ProductName": name,
        "Rate": rate,
        "Gst": gst,
        "StockQuantity": stockQ
    };
    const response = await fetch("/Product/AddNewProduct", {  //when use same server
        method: "post",
        body: JSON.stringify(p),
        headers: {
            "content-type": "application/json"
        }
    });
    const obj = await response.json();
    console.log(obj);
    alert("Product Added Successfully");
    ClearData();
    fetchProducts();
}

const ViewProduct = async (pid) => {
    // alert(pid);
    const response = await fetch("/Product/GetProductById/" + pid, {
        method: "get",
        headers: {
            "content-type": "application/json"
        }
    });
    const p = await response.json();
    document.getElementById("pid").value = p.productId;
    document.getElementById("pname").value = p.productName;
    document.getElementById("rate").value = p.rate;
    document.getElementById("gst").value = p.gst;
    document.getElementById("stockquantity").value = p.stockQuantity;


    document.getElementById("btnupdate").removeAttribute("hidden");
    document.getElementById("btnsubmit").setAttribute("hidden", "hidden");
}


const UpdateProduct = async () => {
    var id = document.getElementById("pid").value;
    var name = document.getElementById("pname").value;
    var rate = document.getElementById("rate").value;
    var gst = document.getElementById("gst").value;
    var stockQ = document.getElementById("stockquantity").value;


    var p = {
        "ProductId":id,
        "ProductName": name,
        "Rate": rate,
        "Gst": gst,
        "StockQuantity": stockQ
    };
    const response = await fetch("/Product/UpdateProduct", {  //when use same server
        method: "post",
        body: JSON.stringify(p),
        headers: {
            "content-type": "application/json"
        }
    });
    const obj = await response.json();
    console.log(obj);
    alert("Product Updated Successfully");
    ClearData();
    fetchProducts();
}

const DeleteProduct = async (id) => {
    if (confirm("Really want to delete?")) {
        const response = await fetch("/Product/DeleteProduct/" + id, {  //when use same server
            method: "post",
            headers: {
                "content-type": "application/json"
            }
        });
        const msg = await response.text();
        // console.log(obj);
        // alert("Product Updated Successfully");
        alert(msg);
        ClearData();
        fetchProducts();
    }
}


const ClearData = () => {
    document.getElementById("pid").value = "";
    document.getElementById("pname").value = "";
    document.getElementById("rate").value = "";
    document.getElementById("gst").value = "";
    document.getElementById("stockquantity").value = "";

    document.getElementById("btnsubmit").removeAttribute("hidden");
    document.getElementById("btnupdate").setAttribute("hidden", "hidden");
}
ClearData();