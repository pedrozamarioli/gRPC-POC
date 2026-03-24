import React, { useState, useEffect, useRef } from "react";
import './SignalRChat.css';
import * as signalR from "@microsoft/signalr";

const SignalRChat = ({ }) => {
    const socket = useRef(null);
    const retryTimeout = useRef(null);
    const pingRef = useRef(null);
    
    const connectionIdRef = useRef(null);
    const [isConnected, setConnected] = useState(false);    
    const [message, setMessage] = useState(null);
    
    const host = "http://localhost:5560";
    const hub = "StandardHub";
    const URL = `${host}/${hub}`;
    const PING_INTERVAL = 30000; // ping the server every 30 seconds
    const CONNECTION_RETRY_INTERVAL = 5000;  

    useEffect(() => {
        const createConnection = () => {
            socket.current = new signalR.HubConnectionBuilder() 
            .withUrl(`${URL}`, { withCredentials: true })
            .withAutomaticReconnect()
            .build();

            socket.current.onclose((error) => {
                console.error("Connection closed...", error);
                setConnected(false);
                connectionIdRef.current = null;
                clearInterval(pingRef.current);
                retryTimeout.current = setTimeout(startConnection, CONNECTION_RETRY_INTERVAL);
            });

            socket.current.on("Message", (message) => {
                setMessage(message);
                console.log("📨 ", JSON.stringify(message));
            });
        };

        const startConnection = async () => {       // because of </React.StrictMode> in index.js, useEffect and startConnection will be called twice in dev
            if (!socket.current || socket.current.state !== signalR.HubConnectionState.Disconnected) {
                return;
            }
            try {
                await socket.current.start();
                connectionIdRef.current = socket.current.connectionId;
                console.log("✅ Connected");
                setConnected(true);

                clearInterval(pingRef.current);
                pingRef.current = setInterval(async () => {
                    if (socket.current?.state === signalR.HubConnectionState.Connected) {
                        try {
                            //const msg = await socket.current.invoke("Ping");
                            //console.log(msg);
                        } catch (error) {
                            console.error("Ping failed", error);
                        }
                    }
                }, PING_INTERVAL);
            } catch (error) {
                console.error(`Connection failed: ${error.message}`);
                console.warn("Retrying in", CONNECTION_RETRY_INTERVAL / 1000, "seconds...");
                setConnected(false);
                retryTimeout.current = setTimeout(startConnection, CONNECTION_RETRY_INTERVAL);
            }
        };

        createConnection();
        startConnection();

        return () => {
            clearTimeout(retryTimeout.current);
            clearInterval(pingRef.current);

            if (socket.current) {
                socket.current.stop().catch(console.error);
                socket.current = null;
            }            
        };
    }, []);    


    const isJson = (value) => {
        if (typeof value === 'string') {
            try {
                JSON.parse(value);
                return true;
            } catch {
                return false;
            }
        }
        if (value !== null && typeof value === 'object') return true;
        
        return false;
    }

    return (
        <div className="mainDiv">
            {!isConnected ? (
                <div>Connecting to websocket...</div>
            ) : (
                <div>
                    <h2>SignalR FE</h2>
                    <br></br>
                    <textarea
                        className="message-box"
                        value={message ? isJson(message) ? JSON.stringify(message) : message : ""}
                        readOnly
                    ></textarea>                    
                </div>
            )}
        </div>
    );
}

export default SignalRChat;