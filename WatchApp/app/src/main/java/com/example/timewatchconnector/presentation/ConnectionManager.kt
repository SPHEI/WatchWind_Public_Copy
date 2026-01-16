package com.example.timewatchconnector.presentation
import android.util.Log
import androidx.compose.runtime.MutableFloatState
import androidx.compose.runtime.MutableState
import java.io.OutputStreamWriter
import java.net.Socket
import java.net.DatagramPacket
import java.net.DatagramSocket
import java.net.InetAddress
import java.net.InetSocketAddress
import kotlin.text.replace
import java.net.ServerSocket
import java.net.SocketTimeoutException

/**
 * Handles the startup and maintenance of the connection between the smartwatch application and the game.
 *
 * @param currentScreen Stores the information on which screen of the application should be displayed.
 * @param objectSelected Contains information whether the player has selected an in-game object or not.
 * @param sendShoot Signals the ConnectionManager to send a message to the game to select an object.
 * @param sendCancel Signals the ConnectionManager to send a message to the game to deselect an object.
 * @param time Stores the currently selected point in the timeline (normalized from 0 to 1).
 * @param loadingMessage Contains the message that should be currently displayed on the loading screen.
 */
class ConnectionManager (
    val currentScreen: MutableState<String>,
    val objectSelected: MutableState<Boolean>,
    val sendShoot: MutableState<Boolean>,
    val sendCancel: MutableState<Boolean>,
    val time: MutableFloatState,
    val loadingMessage: MutableState<String>
){
    /**
     * Used in the while loop of broadcastFun.
     */
    var going = true
    /**
     * Used for the while loops of tcpReceiver and tcpSender.
     */
    var listenGoing = true
    /**
     * Used to prevent closeConnection from running twice.
     */
    var alreadyClosing = false
    /**
     * Stores whether the app is paired with the game.
     */
    var paired = false
    /**
     * Contains the last value of time sent to the game.
     */
    var lastSentTime = 0f

    /**
     *  Thread holding broadcastFun()
     */
    var broadcastThread: Thread? = null
    /**
     *  Thread holding tcpListener()
     */
    var tcpListenerThread: Thread? = null
    /**
     *  Thread holding tcpReceiver()
     */
    var tcpReceiverThread: Thread? = null
    /**
     *  Thread holding tcpSender()
     */
    var tcpSenderThread: Thread? = null

    /**
     * Used as the TCP server.
     */
    var socket: ServerSocket? = null
    /**
     * Used for the UDP broadcast.
     */
    var socketB: DatagramSocket? = null
    /**
     * The socket of the incoming client connection from the game.
     */
    var client: Socket? = null
    /**
     * Used to send messages to the game.
     */
    var writer: OutputStreamWriter? = null

    /**
     * If no socket has been created yet, this function creates one and starts broadcastThread and tcpListenerThread with the broadcastFun and tcpListener functions respectively.
     */
    fun start()
    {
        if(socket == null) {
            socket = ServerSocket(5050)
            Thread {
                while (socket == null) {
                    Thread.sleep(100)
                }

                broadcastThread = Thread { broadcastFun() }
                tcpListenerThread = Thread { tcpListener() }

                broadcastThread?.start()
                tcpListenerThread?.start()
            }.start()
        }
    }


    /**
     * Handles broadcasting the watch's ip address over the local network. It only broadcasts when paired is set to false.
     */
    fun broadcastFun()
    {
        val broadcastAddr = InetAddress.getByName("255.255.255.255")

        val data = "WatchAppForUnityGame".toByteArray()
        loadingMessage.value = "Starting Broadcast"
        // Bind to all interfaces and specified port
        socketB = DatagramSocket(null)
        socketB?.reuseAddress = true
        socketB?.bind(InetSocketAddress(8888))

        loadingMessage.value = "Broadcasting"
        while(going) {
            if (!paired) {
                try {
                    val packet = DatagramPacket(data, data.size, broadcastAddr, 8888)
                    socketB?.send(packet)
                    Log.d("WearUDP", "Broadcasted")
                } catch (e: Exception) {
                    Log.e("WearUDP", "Error broadcasting", e)
                }

                loadingMessage.value = when (loadingMessage.value) {
                    "Broadcasting..." -> "Broadcasting"
                    "Broadcasting" -> "Broadcasting."
                    "Broadcasting." -> "Broadcasting.."
                    "Broadcasting.." -> "Broadcasting..."
                    else -> "Broadcasting"
                }
                Thread.sleep(2000)
            }
            else
            {
                Thread.sleep(2000)
            }
        }
        socketB?.close()
    }
    /**
     * Listens for incoming connections from the game.
     * Once a connection is established it starts tcpReceiverThread and tcpSenderThread with the tcpReceiver and tcpSender functions.
     */
    fun tcpListener()
    {
        try {
            client = socket!!.accept()
            writer = OutputStreamWriter(client!!.getOutputStream())

            writer!!.write("hewwo\n")
            writer!!.flush()
            Log.d("WatchConnectorr", "Message sent")
            loadingMessage.value = "Done!"
            paired = true;
            currentScreen.value = "home"

            tcpReceiverThread = Thread{tcpReceiver()}
            tcpSenderThread = Thread{tcpSender()}

            tcpReceiverThread?.start()
            tcpSenderThread?.start()
        }
        catch (e: Exception)
        {
            Log.e("TCP_CONNECTION_ERROR", e.toString())
        }
    }
    /**
     * Handles incoming messages from the game.
     */
    fun tcpReceiver()
    {
        while(listenGoing)
        {
            try{
                if(client != null) {
                    val buffer = ByteArray(1024)
                    Log.d("WatchConnectorr", "Receiving message")
                    client!!.soTimeout = 500
                    val bytesRead = client!!.getInputStream().read(buffer)
                    val response = String(buffer, 0, bytesRead)

                    Log.d("WatchConnectorr", "Server says: $response")

                    if (response.trim().contains("Select")) {
                        objectSelected.value = true
                        try {
                            time.floatValue = response.trim().substring(6).replace(',', '.').toFloat()
                            lastSentTime = time.floatValue
                        }
                        catch(e: NumberFormatException){}
                    } else if (response.trim() == "Deselect") {
                        objectSelected.value = false
                    }
                    Thread.sleep(100)
                }
                else
                {
                    Thread.sleep(200)
                }
            }
            catch (e: SocketTimeoutException) { }
            catch (e: Exception)
            {
                Log.e("TCP_CONNECTION_ERROR", e.toString())
                Thread{closeConnection()}.start()
            }
        }
    }
    /**
     * Sends necessary data to the game.
     */
    fun tcpSender()
    {
        while(listenGoing)
        {
            try {
                if (writer != null) {
                    if (sendShoot.value) {
                        writer!!.write("Shoot\n")
                        writer!!.flush()
                        sendShoot.value = false
                        Log.d("WatchConnectorr", "Shoot Sent")
                        Thread.sleep(100)
                    } else if (sendCancel.value) {
                        writer!!.write("Cancel\n")
                        writer!!.flush()
                        sendCancel.value = false
                        Thread.sleep(100)
                    } else if (lastSentTime != time.floatValue) {
                        var t = time.floatValue
                        writer!!.write("Time: $t\n")
                        writer!!.flush()
                        lastSentTime = time.floatValue
                        Thread.sleep(10)
                    } else {
                        writer!!.write("Ping!\n")
                        writer!!.flush()
                        Thread.sleep(200)
                    }
                }
                else
                {
                    Thread.sleep(200)
                }
            }
            catch (e: Exception)
            {
                Log.e("TCP_CONNECTION_ERROR", e.toString())
                //closeConnection() Not necessary - also commenting this prevents double reset.
            }
        }
    }
    /**
     * Closes existing connections and threads, and then restarts them.
     */
    fun closeConnection()
    {
        if(alreadyClosing){return}
        try {
            alreadyClosing = true
            listenGoing = false

            tcpReceiverThread?.join()
            tcpSenderThread?.join()


            client?.close()
            client = null

            writer?.close()
            writer = null

            loadingMessage.value = "Reloading."

            currentScreen.value = "load"

            tcpListenerThread = Thread{tcpListener()}
            tcpListenerThread?.start()

            paired = false

            listenGoing = true

            alreadyClosing = false

        }
        catch (e: Exception) {
            Log.e("TCP_RESET_ERROR", e.toString())
        }
    }

    /**
     * Closes all threads and sockets.
     */
    fun destroy()
    {
        going = false
        listenGoing = false

        broadcastThread?.join()
        tcpListenerThread?.join()
        tcpReceiverThread?.join()
        tcpSenderThread?.join()

        socket?.close()
        Log.d("WatchConnectorr", "Done Quitting")
    }

}