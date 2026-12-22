using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Collections.Generic;
using System.Drawing;
using System.Diagnostics;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Speech.Recognition;
using System.Speech.Synthesis;
using System.Text.RegularExpressions;
using Windows.UI.Notifications;
using Windows.UI.Notifications.Management;
using Microsoft.Win32;

class Vision:Form {
 static string dir=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"VisionDesktop");
 static string db=Path.Combine(dir,"inbox.bin");
 static string run=@"Software\Microsoft\Windows\CurrentVersion\Run";
 Dictionary<string,string> apps=new Dictionary<string,string>();
 List<string> rows=new List<string>();
 ListView list=new ListView();
 Label status=new Label(), info=new Label();
 TextBox input=new TextBox(), filter=new TextBox();
 CheckBox voice=new CheckBox(), boot=new CheckBox();
 NotifyIcon tray=new NotifyIcon();
 Timer timer=new Timer();
 SpeechRecognitionEngine mic;
 SpeechSynthesizer speaker;

 static string pref=Path.Combine(dir,"acessos-v2.txt");
 static string[] catalog={
 "Instagram|https://www.instagram.com/direct/inbox/",
 "TikTok|https://www.tiktok.com/messages",
 "Teams|https://teams.microsoft.com/",
 "Claude|https://claude.ai/",
 "ChatGPT|https://chatgpt.com/",
 "Edge|msedge.exe",
 "Roblox|https://www.roblox.com/home",
 "Roblox Studio|https://create.roblox.com/",
 "Explorer|explorer.exe",
 "Netlify|https://app.netlify.com/",
 "InfinityFree|https://dash.infinityfree.com/",
 "PayPal|https://www.paypal.com/br/",
 "Nubank|https://nubank.com.br/",
 "Kiwify|https://dashboard.kiwify.com.br/",
 "Cakto|https://app.cakto.com.br/auth/login/",
 "Hotmart|https://app.hotmart.com/",
 "WhatsApp|https://web.whatsapp.com/",
 "Discord|https://discord.com/app",
 "SMS|https://messages.google.com/web/",
 "E-mails|mailto:",
 "Gmail|https://mail.google.com/",
 "Outlook|https://outlook.live.com/mail/",
 "YouTube|https://studio.youtube.com/"};
 Dictionary<string,string> targets=new Dictionary<string,string>(),original=new Dictionary<string,string>();
 HashSet<string> alerts=new HashSet<string>(),allowed=new HashSet<string>();
 static string Key(string name){
 string k=Norm(name);
 switch(k){
 case "roblox studios":return "roblox studio";
 case "chat gpt":return "chatgpt";
 case "emails":case "email":case "e-mail":return "e-mails";
 case "cacto payments":case "cakto payments":return "cakto";
 case "arquivos":case "explorador de arquivos":return "explorer";
 case "microsoft teams":return "teams";
 case "microsoft edge":return "edge";
 case "otloook":return "outlook";
 default:return k;}
 }
 void Setup(){
 foreach(string entry in catalog){
 var a=entry.Split('|');string k=Key(a[0]);
 string path=a[1];
 foreach(string name in apps.Keys){
 if(name==k||name=="microsoft "+k||name==k+" (new)"||name==k+" (classic)"||name==k+" player"||name==k+" player for "+Norm(Environment.UserName)||name==k+" for "+Norm(Environment.UserName)){path=apps[name];break;}
 }
 if(k=="edge")foreach(var root in new[]{Environment.SpecialFolder.ProgramFilesX86,Environment.SpecialFolder.ProgramFiles,Environment.SpecialFolder.LocalApplicationData}){
 var p=Path.Combine(Environment.GetFolderPath(root),@"Microsoft\Edge\Application\msedge.exe");if(File.Exists(p)){path=p;break;}}
 targets[k]=original[k]=path;
 }
 if(!test&&File.Exists(pref))try{
 foreach(string row in File.ReadAllLines(pref)){
 var a=row.Split('|');if(a.Length!=4||!targets.ContainsKey(a[0]))continue;
 if(a[1]=="1")allowed.Add(a[0]);if(a[2]=="1")alerts.Add(a[0]);
 if(a[3]!=""&&ValidExe(a[3]))targets[a[0]]=a[3];
 }
 }catch{alerts.Clear();allowed.Clear();}
 RefreshApps();
 }
 static bool ValidExe(string p){return Regex.IsMatch(p,@"^[A-Za-z]:\\.+\.exe$",RegexOptions.IgnoreCase)&&File.Exists(p);}
 void RefreshApps(){
 apps.Clear();
 foreach(string k in allowed)apps[k]=targets[k];
 foreach(var x in new[]{"calculadora=calc.exe","bloco de notas=notepad.exe","paint=mspaint.exe","configuracoes=ms-settings:"}){var a=x.Split('=');apps[a[0]]=a[1];}
 input.AutoCompleteCustomSource.Clear();
 input.AutoCompleteCustomSource.AddRange(apps.Keys.OrderBy(k=>k).Select(x=>"vision abrir "+x).ToArray());
 }
 string Source(string name){
 string k=Key(name);
 if(k.Contains("roblox studio"))return "roblox studio";
 if(k=="file explorer"||k=="windows explorer")return "explorer";
 if(k=="mail"||k=="correio"||k=="thunderbird")return "e-mails";
 if(k=="google messages"||k=="mensagens do google")return "sms";
 foreach(string a in targets.Keys)if(k==a||k==a+" (new)"||k==a+" (classic)"||k=="microsoft "+a||k.StartsWith(a+" - ")||k.StartsWith(a+" ("))return a;
 return "";
 }
 void Access(){
 if(test&&!checkUI)return;
 using(var form=new Form{Text="Vision   /   Acessos",StartPosition=FormStartPosition.CenterParent,ClientSize=new Size(850,585),Font=Font,BackColor=BackColor,ForeColor=ForeColor}){
 var g=new DataGridView{Location=new Point(20,105),Size=new Size(810,405),AllowUserToAddRows=false,AllowUserToDeleteRows=false,AllowUserToResizeRows=false,RowHeadersVisible=false,BackgroundColor=Color.White,AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill,Anchor=AnchorStyles.Top|AnchorStyles.Left|AnchorStyles.Bottom|AnchorStyles.Right};
 form.Controls.Add(new Label{Text="Quais aplicativos o Vision pode usar?",Font=new Font("Segoe UI",16,FontStyle.Bold),Location=new Point(20,10),Size=new Size(795,37)});
 form.Controls.Add(new Label{Text="Abrir permite iniciar o app ou site. Alertas filtra a origem informada pelo Windows. Edge inclui todos os sites identificados como Edge. O acesso do sistema à central é amplo. Não informe senhas.",Location=new Point(22,51),Size=new Size(801,52)});
 g.Columns.Add("name","Aplicativo");
 g.Columns.Add(new DataGridViewCheckBoxColumn{HeaderText="Abrir",FillWeight=55});
 g.Columns.Add(new DataGridViewCheckBoxColumn{HeaderText="Alertas",FillWeight=60});
 g.Columns.Add("path","Destino • passe o mouse para detalhes");g.Columns[3].FillWeight=245;
 g.Columns.Add(new DataGridViewButtonColumn{Text="Escolher .exe",UseColumnTextForButtonValue=true});
 g.Columns.Add(new DataGridViewButtonColumn{Text="Padrão",UseColumnTextForButtonValue=true,FillWeight=70});
 foreach(DataGridViewColumn c in g.Columns)c.SortMode=DataGridViewColumnSortMode.NotSortable;
 g.Columns[0].ReadOnly=g.Columns[3].ReadOnly=true;
 var paths=new Dictionary<string,string>(targets);
 Action<DataGridViewRow,string> display=(r,k)=>{var p=paths[k];r.Cells[3].Value=p.StartsWith("https:")?"Site • "+new Uri(p).Host:p=="mailto:"?"E-mail padrão • nova mensagem":File.Exists(p)?"Local • "+Path.GetFileName(p):"Windows • "+p;r.Cells[3].ToolTipText=p;};
 foreach(var e in catalog){var name=e.Split('|')[0];string k=Key(name);var row=g.Rows[g.Rows.Add(name,allowed.Contains(k),alerts.Contains(k))];display(row,k);}
 g.CurrentCellDirtyStateChanged+=(s,e)=>{if(g.IsCurrentCellDirty)g.CommitEdit(DataGridViewDataErrorContexts.Commit);};
 g.CellContentClick+=(s,e)=>{
 if(e.RowIndex<0||e.ColumnIndex<4)return;
 var r=g.Rows[e.RowIndex];string k=Key((string)r.Cells[0].Value);
 if(e.ColumnIndex==5)paths[k]=original[k];
 else using(var d=new OpenFileDialog{Filter="Aplicativo Windows|*.exe",CheckFileExists=true}){
 if(d.ShowDialog(form)!=DialogResult.OK||!ValidExe(d.FileName))return;
 paths[k]=d.FileName;r.Cells[1].Value=true;}
 display(r,k);};
 form.Controls.Add(g);
 var ok=new Button{Text="Salvar e continuar",Location=new Point(629,525),Size=new Size(200,42),BackColor=Color.FromArgb(32,76,77),ForeColor=Color.White,Anchor=AnchorStyles.Bottom|AnchorStyles.Right};
 var cancel=new Button{Text="Voltar sem alterar",Location=new Point(445,525),Size=new Size(172,42),DialogResult=DialogResult.Cancel,Anchor=AnchorStyles.Bottom|AnchorStyles.Right};
 form.Controls.Add(ok);form.Controls.Add(cancel);
 ok.Click+=(s,e)=>{
 g.EndEdit();var data=new List<string>();var op=new HashSet<string>();var al=new HashSet<string>();
 foreach(DataGridViewRow r in g.Rows){string k=Key((string)r.Cells[0].Value);if(Convert.ToBoolean(r.Cells[1].Value))op.Add(k);if(Convert.ToBoolean(r.Cells[2].Value))al.Add(k);data.Add(k+"|"+(op.Contains(k)?"1":"0")+"|"+(al.Contains(k)?"1":"0")+"|"+(paths[k]==original[k]?"":paths[k]));}
 try{Directory.CreateDirectory(dir);File.WriteAllLines(pref,data);}catch(Exception ex){MessageBox.Show(ex.Message);return;}
 allowed=op;alerts=al;targets=paths;RefreshApps();if(mic!=null)Listen();
 if(alerts.Count==0&&timer.Enabled)Start(false);
 form.DialogResult=DialogResult.OK;};
 if(checkUI){
 form.Opacity=0;
 form.Shown+=(sender,args)=>{if(g.Rows.Count==23){g.Rows[0].Cells[1].Value=true;ok.PerformClick();}else form.Close();};
 }
 var outcome=form.ShowDialog(this);if(outcome!=DialogResult.OK&&!timer.Enabled&&alerts.Count>0&&File.Exists(db+".on"))Start(false);if(outcome==DialogResult.OK){info.Text=allowed.Count+" destinos liberados. "+alerts.Count+" origens de alertas selecionadas.";if(alerts.Count>0&&!timer.Enabled)Start(true);}
 }
 }


 bool busy,test,checkUI;
 Button watch,talk;
 [DllImport("user32.dll")] static extern bool RegisterHotKey(IntPtr h,int id,uint flags,uint key);
 [DllImport("user32.dll")] static extern bool UnregisterHotKey(IntPtr h,int id);
 protected override void WndProc(ref Message m){if(m.Msg==786) Report();base.WndProc(ref m);}
 static string Norm(string s){return Regex.Replace(s.ToLowerInvariant().Normalize(NormalizationForm.FormD),@"\p{Mn}","").Trim();}
 static string Greeting(int h){return h>=5&&h<12?"Bom dia":h>=12&&h<18?"Boa tarde":"Boa noite";}
 static string Category(string s){
 s=Norm(s);
 if(Regex.IsMatch(s,"pix recebido|pagamento recebido|recebeu (um pix|r\\$)|transferencia recebida|deposito recebido"))return "Possível crédito";
 if(s.Contains("youtube")&&Regex.IsMatch(s,"coment|respondeu|replied"))return "Comentário";
 if(Regex.IsMatch(s,"gmail|outlook|e-mail|thunderbird|correio"))return Regex.IsMatch(s,"entrevista|proposta|vaga|prazo|reuniao|urgente|orcamento|cliente|etec")?"E-mail prioritário":"E-mail";
 if(Regex.IsMatch(s,"whatsapp|instagram|tiktok|messenger"))return "Social";
 return "Geral";
 }
 static string Pack(string s){return Convert.ToBase64String(ProtectedData.Protect(Encoding.UTF8.GetBytes(s),null,DataProtectionScope.CurrentUser));}
 static string Unpack(string s){return Encoding.UTF8.GetString(ProtectedData.Unprotect(Convert.FromBase64String(s),null,DataProtectionScope.CurrentUser));}
 void Save(){
 if(test)return;
 Directory.CreateDirectory(dir);
 File.WriteAllText(db+".tmp",Pack(string.Join("\n",rows)));
 if(File.Exists(db))File.Replace(db+".tmp",db,null);else File.Move(db+".tmp",db);
 }
 void Add(string id,DateTime date,string app,string body){
 if(rows.Any(r=>r.StartsWith(id+"|")))return;
 string clean=Regex.Replace(app+" "+body,@"\s+"," ");
 if(Regex.IsMatch(Norm(clean),@"\b(otp|2fa|codigo de (acesso|seguranca|verificacao)|verification code|senha)\b"))return;
 rows.Insert(0,id+"|"+date.ToString("dd/MM HH:mm")+"|"+Category(clean)+"|"+Regex.Replace(app,@"[\r\n|]"," ")+"|"+Regex.Replace(body,@"[\r\n|]"," "));
 if(rows.Count>1000)rows.RemoveAt(1000);
 }
 void Render(){
 list.BeginUpdate();list.Items.Clear();
 foreach(string r in rows.Where(x=>!x.StartsWith("#")&&Norm(x).Contains(Norm(filter.Text)))){
 string[] a=r.Split('|');var item=new ListViewItem(a.Skip(1).ToArray());item.Tag=r;item.ToolTipText=a[4];list.Items.Add(item);}
 list.EndUpdate();
 }
 async void Poll(){
 if(busy)return;busy=true;
 try{
 var listener=UserNotificationListener.Current;
 if(listener.GetAccessStatus()!=UserNotificationListenerAccessStatus.Allowed){Stop();status.Text="Acesso indisponível. Confira as permissões de notificações no Windows.";return;}
 var items=await listener.GetNotificationsAsync(NotificationKinds.Toast);
 if(!timer.Enabled)return;
 var old=rows.FirstOrDefault();
 foreach(var n in items.OrderBy(x=>x.CreationTime)){
 try{
 var origin=n.AppInfo.DisplayInfo.DisplayName;if(!alerts.Contains(Source(origin)))continue;
 var b=n.Notification.Visual.GetBinding(KnownNotificationBindings.ToastGeneric);
 if(b==null)continue;
 string t=string.Join(" • ",b.GetTextElements().Select(x=>x.Text));
 string id=n.Id+"-"+n.CreationTime.UtcDateTime.Ticks;
 if(!rows.Any(x=>x.StartsWith("#"+id+"|")))Add(id,n.CreationTime.LocalDateTime,n.AppInfo.DisplayInfo.DisplayName,t);
 }catch(Exception){continue;}
 }
 status.Text="Monitor ativo   •   Última consulta às "+DateTime.Now.ToString("HH:mm:ss");
 if(old!=rows.FirstOrDefault()){Render();Save();}
 }catch(Exception ex){status.Text="Falha na consulta ou gravação • "+ex.Message;}finally{busy=false;}
 }
 void Stop(){timer.Stop();watch.Text="Ativar monitor";}
 async void Start(bool ask){
 if(timer.Enabled){Stop();status.Text="Monitor pausado";if(File.Exists(db+".on"))File.Delete(db+".on");return;}
 try{
 if(alerts.Count==0){status.Text="Selecione as origens em Acessos antes de ativar.";return;}
 var l=UserNotificationListener.Current;
 var a=ask?await l.RequestAccessAsync():l.GetAccessStatus();
 if(a!=UserNotificationListenerAccessStatus.Allowed){status.Text="Sem acesso às notificações. Verifique a privacidade do Windows e a identidade do pacote.";return;}
 Directory.CreateDirectory(dir);File.WriteAllText(db+".on","1");
 timer.Start();watch.Text="Pausar monitor";Poll();
 }catch(Exception e){status.Text="Monitor indisponível • "+e.Message;}
 }
 void Reveal(){Show();WindowState=FormWindowState.Normal;Activate();input.Focus();}
 void Report(){
 if(!test)Reveal();filter.Clear();
 var pending=rows.Where(x=>!x.StartsWith("#")).ToList();
 info.Text=Greeting(DateTime.Now.Hour)+"! "+(pending.Count==0?"Nenhum alerta pendente no Vision.":pending.Count+" pendente(s). "+string.Join(", ",pending.GroupBy(x=>x.Split('|')[2]).Select(g=>g.Count()+" de "+g.Key))+".");
 if(voice.Checked)try{if(speaker==null){speaker=new SpeechSynthesizer();var v=speaker.GetInstalledVoices().FirstOrDefault(x=>x.Enabled&&x.VoiceInfo.Culture.Name.StartsWith("pt"));if(v!=null)speaker.SelectVoice(v.VoiceInfo.Name);}speaker.SpeakAsyncCancelAll();speaker.SpeakAsync(info.Text);}catch{status.Text="Síntese de voz indisponível.";}
 }
 void Command(string s){
 s=Regex.Replace(Norm(s),@"^vision[ ,]*","");
 if(s==""||s=="resumo"){Report();return;}
 s=Regex.Replace(s,@"^(abra|abrir|abre|iniciar) (o |a )?","");
 string path;
 s=Key(s);if(targets.ContainsKey(s)&&!allowed.Contains(s)){info.Text="Abertura desativada. Clique em Acessos para permitir.";return;}
 if(apps.TryGetValue(s,out path)){
 try{if(!test)Process.Start(new ProcessStartInfo(path){UseShellExecute=true});info.Text="Abrindo "+s+"…";}catch(Exception e){info.Text=e.Message;}
 }else info.Text="Use o nome da lista. Sugestões: "+string.Join(", ",apps.Keys.Where(x=>x.Contains(s)).Take(5));
 }
 void Listen(){
 if(mic!=null){mic.Dispose();mic=null;talk.Text="Ativar microfone";return;}
 try{
 var rec=SpeechRecognitionEngine.InstalledRecognizers().OrderByDescending(x=>x.Culture.Name.StartsWith("pt")).First();
 mic=new SpeechRecognitionEngine(rec);
 var gb=new GrammarBuilder();gb.Culture=rec.Culture;
 gb.Append(new Choices(new[]{"vision"}.Concat(apps.Keys.Select(k=>"vision abrir "+k)).ToArray()));
 mic.LoadGrammar(new Grammar(gb));
 mic.SpeechRecognized+=(s,e)=>{if(e.Result.Confidence>=0.8)BeginInvoke(new Action(()=>{if(mic!=null)Command(e.Result.Text);}));};
 mic.SetInputToDefaultAudioDevice();mic.RecognizeAsync(RecognizeMode.Multiple);talk.Text="Desligar microfone";status.Text="Escutando • "+rec.Culture.Name;
 }catch{if(mic!=null)mic.Dispose();mic=null;info.Text="Reconhecimento de fala indisponível. Use Ctrl + Alt + V ou digite Vision.";}
 }
 T Place<T>(T c,string t,int x,int y,int w,int h) where T:Control{
 c.Text=t;c.SetBounds(x,y,w,h);Controls.Add(c);return c;
 }
 Button Btn(string t,int x,int y,int w,Action f){
 var b=Place(new Button(),t,x,y,w,36);b.FlatStyle=FlatStyle.Flat;b.FlatAppearance.BorderSize=0;b.BackColor=Color.FromArgb(32,76,77);b.ForeColor=Color.White;b.Click+=(s,e)=>f();return b;
 }

 Vision(bool testing){
 test=testing;
 Text="Vision   /   Assistente local";Font=new Font("Segoe UI",10);BackColor=Color.FromArgb(243,246,245);ForeColor=Color.FromArgb(23,51,57);
 ClientSize=new Size(930,605);FormBorderStyle=FormBorderStyle.FixedSingle;MaximizeBox=false;StartPosition=FormStartPosition.CenterScreen;
 Place(new Label(),"VISION",24,17,156,43).Font=new Font("Segoe UI",21,FontStyle.Bold);
 Place(status,"Monitor desligado   •   Ctrl + Alt + V para o resumo",183,25,555,40);Btn("Acessos",754,17,151,Access);
 Place(info,"Digite Vision ou escolha um aplicativo para abrir.",26,72,880,54).Font=new Font("Segoe UI",13);
 foreach(string root in new[]{Environment.GetFolderPath(Environment.SpecialFolder.Programs),Environment.GetFolderPath(Environment.SpecialFolder.CommonPrograms)})
 try{foreach(string p in Directory.GetFiles(root,"*.lnk",SearchOption.AllDirectories)){
 string k=Norm(Path.GetFileNameWithoutExtension(p));if(!Regex.IsMatch(k,"uninstall|desinstal|remove|reset|format|limpeza"))apps[k]=p;}}catch{}
 foreach(string pair in new[]{"calculadora=calc.exe","bloco de notas=notepad.exe","arquivos=explorer.exe","configuracoes=ms-settings:","whatsapp=https://web.whatsapp.com","instagram=https://www.instagram.com/direct/inbox/","tiktok=https://www.tiktok.com/messages","youtube=https://studio.youtube.com","gmail=https://mail.google.com","chrome=chrome.exe","edge=msedge.exe","paint=mspaint.exe","gerenciador de tarefas=taskmgr.exe"}){
 var a=pair.Split('=');if(!apps.ContainsKey(a[0]))apps[a[0]]=a[1];}
 Setup();Place(input,"",26,132,593,32).Font=new Font("Segoe UI",14);
 input.AutoCompleteMode=AutoCompleteMode.SuggestAppend;input.AutoCompleteSource=AutoCompleteSource.CustomSource;
 AcceptButton=Btn("Executar",630,130,126,()=>{Command(input.Text);input.Clear();});
 Btn("Resumo",766,130,139,Report);
 Place(new Label(),"PENDÊNCIAS    /    Clique duas vezes para ler",26,193,465,26);
 Place(filter,"",520,187,225,28);filter.TextChanged+=(s,e)=>Render();
 Btn("Limpar filtro",756,182,149,()=>filter.Clear());
 Place(list,"",26,223,879,236);list.View=View.Details;list.FullRowSelect=true;list.HideSelection=false;list.ShowItemToolTips=true;
 list.Columns.Add("Horário",110);list.Columns.Add("Tipo",155);list.Columns.Add("Origem",147);list.Columns.Add("Conteúdo",441);
 list.DoubleClick+=(s,e)=>{if(list.SelectedItems.Count>0)MessageBox.Show(list.SelectedItems[0].ToolTipText,"Vision");};
 watch=Btn("Ativar monitor",26,475,153,()=>Start(true));
 talk=Btn("Ativar microfone",188,475,171,Listen);
 Btn("Marcar como visto",368,475,165,()=>{
 foreach(ListViewItem i in list.SelectedItems){string r=(string)i.Tag;rows[rows.IndexOf(r)]="#"+r.Split('|')[0]+"|";}
 Render();Save();info.Text="Seleção revisada. O conteúdo foi removido do histórico local.";});
 Btn("Aplicativos",542,475,134,()=>{
 var f=new Form{Text="Vision • Selecione para abrir",Size=new Size(410,500),StartPosition=FormStartPosition.CenterParent};
 var l=new ListBox{Dock=DockStyle.Fill,Font=Font};f.Controls.Add(l);l.Items.AddRange(apps.Keys.OrderBy(k=>k).ToArray());l.DoubleClick+=(s,e)=>{if(l.SelectedItem!=null){Command((string)l.SelectedItem);f.Close();}};f.ShowDialog(this);});
 Btn("Apagar histórico",685,475,220,()=>{if(MessageBox.Show("Apagar o histórico local? Alertas ainda presentes no Windows podem reaparecer.","Vision",MessageBoxButtons.YesNo)==DialogResult.Yes){rows.Clear();Save();Render();}});
 Place(voice,"Falar resumo",26,524,147,31);
 Place(boot,"Iniciar com Windows",188,524,204,31);
 try{boot.Checked=Registry.GetValue(@"HKEY_CURRENT_USER\"+run,"VisionDesktop",null)!=null;}catch{boot.Enabled=false;}
 boot.CheckedChanged+=(s,e)=>{try{using(var key=Registry.CurrentUser.CreateSubKey(run)){if(boot.Checked)key.SetValue("VisionDesktop","\""+Application.ExecutablePath+"\" /tray");else key.DeleteValue("VisionDesktop",false);}}catch{status.Text="Não foi possível alterar a inicialização.";}};
 Place(new Label(),"Minimizar envia para a bandeja. Fechar encerra o Vision.",398,530,510,25);
 Place(new Label(),"Somente alertas recebidos pelo Windows. Revise respostas nos apps e confirme créditos no banco.",26,565,880,28);
 timer.Interval=2000;timer.Tick+=(s,e)=>Poll();
 if(test)return;
 tray.Icon=SystemIcons.Application;tray.Text="Vision";tray.Visible=true;tray.DoubleClick+=(s,e)=>Reveal();
 tray.ContextMenu=new ContextMenu();tray.ContextMenu.MenuItems.Add("Resumo",(s,e)=>Report());tray.ContextMenu.MenuItems.Add("Sair",(s,e)=>Close());
 Resize+=(s,e)=>{if(WindowState==FormWindowState.Minimized)Hide();};
 FormClosed+=(s,e)=>{timer.Stop();UnregisterHotKey(Handle,1);tray.Dispose();if(mic!=null)mic.Dispose();if(speaker!=null)speaker.Dispose();};
 Shown+=(s,e)=>{
 try{if(File.Exists(db))rows=Unpack(File.ReadAllText(db)).Split(new[]{'\n'},StringSplitOptions.RemoveEmptyEntries).ToList();Render();}
 catch{MessageBox.Show("Histórico ilegível. Preserve o arquivo inbox.bin antes de continuar.");Close();return;}
 info.Text=Greeting(DateTime.Now.Hour)+"! Selecione Acessos para configurar os aplicativos.";if(!RegisterHotKey(Handle,1,0x4003,86))status.Text="Atalho ocupado. Use o botão Resumo.";
 if(!Environment.GetCommandLineArgs().Contains("/tray"))Access();
 if(!timer.Enabled&&alerts.Count>0&&File.Exists(db+".on")&&Environment.GetCommandLineArgs().Contains("/tray"))Start(false);
 if(Environment.GetCommandLineArgs().Contains("/tray"))Hide();
 };
 }
 [STAThread] static int Main(string[] args){
 Application.EnableVisualStyles();
 if(args.Contains("/demo")){var d=new Vision(true);d.Text="Vision • DEMONSTRAÇÃO / dados fictícios";d.watch.Enabled=d.talk.Enabled=d.boot.Enabled=false;d.status.Text="DEMONSTRAÇÃO • Alertas fictícios e abertura simulada";string[] names={"WhatsApp","Instagram","TikTok","YouTube","Outlook","Banco"};string[] texts={"Lucas • Ensaio às 19h?","Ana • Pode enviar o portfólio?","Nova mensagem de Caio","Mia comentou no seu vídeo","Entrevista de estágio amanhã","Pix recebido • R$ 25,00"};for(int j=0;j<6;j++)d.Add(j.ToString(),DateTime.Now.AddMinutes(j-6),names[j],texts[j]);d.Render();d.Report();Application.Run(d);return 0;}if(args.Contains("/test")){
 try{
 using(var f=new Vision(true)){
 dir=Path.Combine(Path.GetTempPath(),"VisionCheck-"+Guid.NewGuid().ToString("N"));pref=Path.Combine(dir,"options.txt");
 f.checkUI=true;f.Access();if(!f.allowed.Contains("instagram")||File.ReadAllLines(pref).Length!=23)return 9;
 File.Delete(pref);Directory.Delete(dir);f.allowed.Clear();f.RefreshApps();
 if(f.targets.Count!=23||f.apps.ContainsKey("gmail")||f.Source("Microsoft Teams")!="teams"||f.Source("Roblox Studio")!="roblox studio"||f.Source("Outro")!="")return 6;
 f.allowed.Add("gmail");f.RefreshApps();f.Command("Vision abrir Gmail");if(!f.info.Text.StartsWith("Abrindo"))return 7;
 f.allowed.Clear();f.RefreshApps();f.Command("Vision abrir Gmail");if(!f.info.Text.Contains("desativada"))return 8;
 f.Add("1",DateTime.Now,"WhatsApp","Olá");f.Add("1",DateTime.Now,"WhatsApp","Olá");
 f.Add("2",DateTime.Now,"Gmail","Entrevista");f.Add("3",DateTime.Now,"Banco","Pix recebido");
 f.Add("4",DateTime.Now,"YouTube","comentou");f.Add("5",DateTime.Now,"Teste","Código de verificação");
 if(f.rows.Count!=4||Unpack(Pack("Olá"))!="Olá"||Greeting(5)!="Bom dia"||Greeting(12)!="Boa tarde"||Greeting(18)!="Boa noite")return 2;
 f.Render();var sw=Stopwatch.StartNew();f.Command("Vision");sw.Stop();
 File.WriteAllText("test.log",f.info.Text+f.list.Items.Count);if(f.list.Items.Count!=4||!f.info.Text.Contains("Comentário")||!f.info.Text.Contains("prioritário")||!f.info.Text.Contains("crédito"))return 3;
 f.Command("Vision, abra a calculadora");if(!f.info.Text.StartsWith("Abrindo"))return 4;
 string access;try{access=UserNotificationListener.Current.GetAccessStatus().ToString();}catch(Exception e){access=e.Message;}
 File.WriteAllText("test.log","OK "+sw.ElapsedMilliseconds+" ms; "+access+"; apps "+f.apps.Count);
 }return 0;
 }catch(Exception e){File.WriteAllText("test.log",e.ToString());return 1;}
 }
 bool first;using(var mutex=new System.Threading.Mutex(true,"VisionDesktopLocalV1",out first)){if(first)Application.Run(new Vision(false));else MessageBox.Show("Vision já está aberto. Use Ctrl + Alt + V.");}
 return 0;
 }
}




