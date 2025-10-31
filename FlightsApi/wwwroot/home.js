

const getFlightsFromServer = async () => {
    try {
        const response = await fetch("api/flights")
        if (response.ok) {
            const data = await response.json()
            alert(data)
        }
        else {
            throw new Error("error in recieving flights from server")
        }
    }
    catch(e) {
        alert(e)
    }
   
}

const addFlightsToServer = async () => {

    try {
        const flightNumber = document.querySelector("#txtFlightNumber").value
        const source = document.querySelector("#txtSource").value
        const destination = document.querySelector("#txtDest").value
        const airplainId = document.querySelector("#txtAirplainId").value

        if (source.length < 2) {
            alert("source must be longer")
            return
        }
        

        const flight = { flightNumber, source, destination, airplainId }

        const response = await fetch("api/flights", {
            method: "POST",
            headers: {
                "content-type": "application/json"
            },
            body: JSON.stringify(flight)
        })
        if (response.ok) {
            alert("טיסה נוספה בהצלחה")
        }
        else {
            alert("ארעה תקלה בהוספת הטיסה, נסה שנית")
        }

    }
    catch ( e) {
        alert(e)
    }

}
const updateFlight = async() => {
    try {
        const flightNumber = document.querySelector("#txtFlightNumber").value
        const source = "USA"
        const destination = document.querySelector("#txtDest").value
        const airplainId = document.querySelector("#txtAirplainId").value

        const id = 1
        const flight = { flightNumber, source, destination, airplainId }

        const response = await fetch(`api/flights/${id}`, {
            method: "PUT",
            headers: {
                "content-type": "application/json"
            },
            body: JSON.stringify(flight)
        })
        if (!response.ok)
            throw ("Error updating flight")
        alert("Flight Updated succesfully")
    } catch (e) {
        alert(e)
    }
        

}