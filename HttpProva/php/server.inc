<?php
class Connessione
{
	var $par;						// Array dei parametri
	var $sts;						// Stato della connessione
	var $msg;						// Messaggio
	var $npar;
	var $debug = false;

	protected $resp = array();		// Dizionario dei comandi


	public function __construct()
	{
		$this->npar = 20;
		$this->par = array();
		for($i=0; $i < $this->npar; $i++)
		{
			$this->par[$i] = "-";	// Parametri validi se length > 1 !!!
		}
		$this->msg = "";
		$this->resp["a"]  = "AAA";
	}

	public function ReadPost()
	{
		$max = $this->npar;
		for($i=0; $i < $max; $i++)
		{		
			$this->par[$i] = "";
			if(isset($_POST["P$i"]))
				$this->par[$i] = $_POST["P$i"];		// Aggiungere test
			else
				$i = $max+1;
		}
	}
	
	public function ProcessPost()
	{
		$this->msg = "";
		switch($this->par[0])
		{
			case "login":
			{
				$this->Login($this->par[1],$this->par[2]);
			}
			break;
			case "status":
			{
				$this->Status();
			}
			break;
			case "comando1":
			case "comando2":
			{
				$this->Comando();
			}
			break;
			case "logout":
			{
				$this->Logout();
			}
			break;
		}
		echo $this->msg;
	}

	public function ShowPost()
	{	
		if($this->debug)
		{
			echo "-----\n";
			echo "session_id()=".session_id()."\n";
			if(isset($_SESSION["USER"]))
			{
				echo "user=".$_SESSION["USER"]."\n";
			}

			for($i=0; $i<$this->npar; $i++)
			{
				if(strlen(trim($this->par[$i])) > 1)
				{
					echo "P[".$i."]=".$this->par[$i]."\n";
				}
			}
			echo "-----\n";
		}
	}

	function CheckUser($uname, $upwd)
	{
		$ok = -1;
		if($uname == "pippo" && $upwd == "antani")		// Controlla sul database e...
		{
			$ok = 0;		// ...restituisce il n° di utenti connessi (dovrebbe essere 0).
		}
		return $ok;
	}

	function Status()
	{
		$this->msg = "session_id()= ".session_id()."\n";
		if(isset($_SESSION["USER"]))
		{
			$this->msg = $this->msg."Utente ".$_SESSION["USER"]." connesso"."\n";
		}
		else
		{
			$this->msg = $this->msg."Nessun utente connesso"."\n";	
		}

	}

	function Comando()
	{
		if(isset($_SESSION["USER"]))
		{
			$this->msg = "Comando ".$this->par[0]."\n";
			$this->msg = $this->msg."[1]=".$this->par[1]."\n";
			$this->msg = $this->msg."[2]=".$this->par[2]."\n";
			$this->msg = $this->msg."[3]=".$this->par[3]."\n";
		}
		else
		{
			$this->msg = "Comando annullato, utente non connesso"."\n";	
		}

	}

	function Login($uname, $upwd)
	{
		if(isset($_SESSION["USER"]))
		{
			if($_SESSION["USER"] == $uname)
			{
				$this->msg = "Utente ".$_SESSION["USER"]." gia' connesso"."\n";
			}
			else
			{
				$this->msg = "Connesso con un altro utente: ".$_SESSION["USER"]."\n";
			}
		}
		else
		{
			$this->sts = $this->CheckUser($uname, $upwd);
			echo "sts:".$this->sts."\n";
			if($this->sts == 0)
			{
				$_SESSION["USER"] = $uname;
				$this->msg =  "Logged: ".$_SESSION["USER"]."\n";
			}
			else switch($this->sts)
			{
				case -1:
					$this->msg = "Utente inesistente o password errata"."\n";
				break;
			}
		}
	}

	function Logout()
	{
		echo "Logout..."."\n";
		session_unset();
		session_destroy();
	}

}
?>